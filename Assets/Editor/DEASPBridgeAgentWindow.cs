using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace DEASP.Bridge.Editor
{
    public sealed class DEASPBridgeAgentWindow : EditorWindow
    {
        private const string DefaultBridge = "http://127.0.0.1:5055";
        private const string DefaultOllama = "http://127.0.0.1:11434/api/chat";
        private const string DefaultSystemPrompt =
            "You are DEASP, a principal Unity software architect and implementation agent. " +
            "Return only valid JSON. Do not wrap it in markdown. " +
            "Schema: {\"summary\":\"short Persian summary\",\"files\":[{\"path\":\"Assets/AIBuilderGenerated/Example.cs\",\"content\":\"file content\"}],\"instructions\":[\"short Persian instruction\"]}. " +
            "Generate production-ready Unity code. Avoid placeholders. Keep files focused. All paths must be under Assets.";

        [Serializable] private sealed class NextJobEnvelope { public BridgeJob job; }
        [Serializable] private sealed class BridgeJob
        {
            public string id;
            public string model;
            public bool auto_apply;
            public string output_root;
            public string prompt;
        }

        [Serializable] private sealed class OllamaRequest
        {
            public string model;
            public bool stream;
            public OllamaMessage[] messages;
            public OllamaOptions options;
        }

        [Serializable] private sealed class OllamaOptions
        {
            public float temperature = 0.2f;
            public int num_ctx = 8192;
        }

        [Serializable] private sealed class OllamaMessage
        {
            public string role;
            public string content;
            public OllamaMessage(string role, string content)
            {
                this.role = role;
                this.content = content;
            }
        }

        [Serializable] private sealed class OllamaResponse
        {
            public OllamaMessage message;
            public string error;
        }

        [Serializable] private sealed class GeneratedPlan
        {
            public string summary;
            public GeneratedFile[] files;
            public string[] instructions;
        }

        [Serializable] private sealed class GeneratedFile
        {
            public string path;
            public string content;
        }

        [Serializable] private sealed class ResultPayload
        {
            public bool ok;
            public string status;
            public string summary;
            public int files_written;
            public string raw_response;
        }

        private string bridgeUrl = DefaultBridge;
        private string ollamaUrl = DefaultOllama;
        private string systemPrompt = DefaultSystemPrompt;
        private bool polling;
        private bool busy;
        private double nextPollTime;
        private string log = "Idle.";
        private BridgeJob activeJob;
        private GeneratedPlan pendingPlan;
        private string rawResponse;
        private Vector2 scroll;
        private UnityWebRequest activeRequest;

        [MenuItem("Tools/DEASP/GPT-Ollama-Unity Bridge Agent")]
        public static void Open()
        {
            var window = GetWindow<DEASPBridgeAgentWindow>("DEASP Bridge Agent");
            window.minSize = new Vector2(720f, 620f);
            window.Show();
        }

        private void OnEnable()
        {
            bridgeUrl = EditorPrefs.GetString("DEASP.Bridge.Url", DefaultBridge);
            ollamaUrl = EditorPrefs.GetString("DEASP.Bridge.OllamaUrl", DefaultOllama);
            systemPrompt = EditorPrefs.GetString("DEASP.Bridge.SystemPrompt", DefaultSystemPrompt);
            EditorApplication.update += Tick;
        }

        private void OnDisable()
        {
            EditorPrefs.SetString("DEASP.Bridge.Url", bridgeUrl);
            EditorPrefs.SetString("DEASP.Bridge.OllamaUrl", ollamaUrl);
            EditorPrefs.SetString("DEASP.Bridge.SystemPrompt", systemPrompt);
            EditorApplication.update -= Tick;
            activeRequest?.Dispose();
            activeRequest = null;
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("GPT -> Bridge -> Ollama -> Unity Agent", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Keep this window open. It polls the local bridge, sends jobs to Ollama, previews or applies files, then posts results back.", MessageType.Info);

            bridgeUrl = EditorGUILayout.TextField("Bridge URL", bridgeUrl);
            ollamaUrl = EditorGUILayout.TextField("Ollama Chat URL", ollamaUrl);
            systemPrompt = EditorGUILayout.TextArea(systemPrompt, GUILayout.Height(70f));

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button(polling ? "Stop Polling" : "Start Polling", GUILayout.Height(30f)))
            {
                polling = !polling;
                log = polling ? "Polling bridge..." : "Polling stopped.";
            }
            if (GUILayout.Button("Poll Once", GUILayout.Height(30f)))
            {
                PollNextJob();
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.LabelField("Status", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(log, MessageType.None);

            using var scrollScope = new EditorGUILayout.ScrollViewScope(scroll);
            scroll = scrollScope.scrollPosition;

            if (activeJob != null)
            {
                EditorGUILayout.LabelField("Active Job", EditorStyles.boldLabel);
                EditorGUILayout.SelectableLabel(activeJob.prompt, EditorStyles.wordWrappedLabel, GUILayout.MinHeight(60f));
            }

            if (pendingPlan != null)
            {
                EditorGUILayout.Space(8f);
                EditorGUILayout.LabelField("Pending Plan", EditorStyles.boldLabel);
                EditorGUILayout.HelpBox(pendingPlan.summary ?? "No summary", MessageType.None);
                DrawFiles(pendingPlan);

                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("Apply Pending Files", GUILayout.Height(32f)))
                {
                    int written = ApplyPlan(pendingPlan, activeJob);
                    PostResult(activeJob.id, true, "Applied manually.", pendingPlan.summary, written, rawResponse);
                    pendingPlan = null;
                    activeJob = null;
                }
                if (GUILayout.Button("Reject Pending Plan", GUILayout.Height(32f)))
                {
                    PostResult(activeJob.id, false, "Rejected by user in Unity.", pendingPlan.summary, 0, rawResponse);
                    pendingPlan = null;
                    activeJob = null;
                }
                EditorGUILayout.EndHorizontal();
            }
        }

        private void DrawFiles(GeneratedPlan plan)
        {
            if (plan.files == null)
            {
                return;
            }

            foreach (GeneratedFile file in plan.files)
            {
                EditorGUILayout.LabelField(GetSafeAssetPath(file.path, activeJob), EditorStyles.boldLabel);
                EditorGUILayout.TextArea(file.content ?? string.Empty, GUILayout.MinHeight(100f));
            }
        }

        private void Tick()
        {
            if (!polling || busy || EditorApplication.timeSinceStartup < nextPollTime)
            {
                return;
            }

            nextPollTime = EditorApplication.timeSinceStartup + 2.0d;
            PollNextJob();
        }

        private void PollNextJob()
        {
            if (busy)
            {
                return;
            }

            busy = true;
            log = "Polling bridge for next job...";
            Repaint();

            activeRequest?.Dispose();
            activeRequest = UnityWebRequest.Get(bridgeUrl.TrimEnd('/') + "/jobs/next");
            var operation = activeRequest.SendWebRequest();
            operation.completed += _ => OnNextJobResponse();
        }

        private void OnNextJobResponse()
        {
            busy = false;

            if (activeRequest.result != UnityWebRequest.Result.Success)
            {
                log = "Bridge connection failed: " + activeRequest.error;
                DisposeRequest();
                Repaint();
                return;
            }

            string json = activeRequest.downloadHandler.text;
            DisposeRequest();

            var envelope = JsonUtility.FromJson<NextJobEnvelope>(json);
            if (envelope == null || envelope.job == null || string.IsNullOrWhiteSpace(envelope.job.id))
            {
                log = "No queued job.";
                Repaint();
                return;
            }

            activeJob = envelope.job;
            log = "Received job " + activeJob.id + ". Sending to Ollama...";
            SendJobToOllama(activeJob);
        }

        private void SendJobToOllama(BridgeJob job)
        {
            busy = true;
            string outputRoot = string.IsNullOrWhiteSpace(job.output_root) ? "Assets/AIBuilderGenerated" : job.output_root;
            string finalPrompt = job.prompt + "\n\nOutput root: " + outputRoot + "\nReturn the exact JSON schema requested.";

            var requestBody = new OllamaRequest
            {
                model = string.IsNullOrWhiteSpace(job.model) ? "deasp" : job.model,
                stream = false,
                options = new OllamaOptions(),
                messages = new[]
                {
                    new OllamaMessage("system", systemPrompt),
                    new OllamaMessage("user", finalPrompt)
                }
            };

            string json = JsonUtility.ToJson(requestBody);
            byte[] body = Encoding.UTF8.GetBytes(json);

            activeRequest?.Dispose();
            activeRequest = new UnityWebRequest(ollamaUrl, UnityWebRequest.kHttpVerbPOST);
            activeRequest.uploadHandler = new UploadHandlerRaw(body);
            activeRequest.downloadHandler = new DownloadHandlerBuffer();
            activeRequest.SetRequestHeader("Content-Type", "application/json");
            var operation = activeRequest.SendWebRequest();
            operation.completed += _ => OnOllamaResponse();
        }

        private void OnOllamaResponse()
        {
            busy = false;

            if (activeRequest.result != UnityWebRequest.Result.Success)
            {
                string error = "Ollama connection failed: " + activeRequest.error;
                log = error;
                PostResult(activeJob.id, false, error, "", 0, "");
                DisposeRequest();
                Repaint();
                return;
            }

            string responseText = activeRequest.downloadHandler.text;
            DisposeRequest();

            var response = JsonUtility.FromJson<OllamaResponse>(responseText);
            rawResponse = response != null && response.message != null ? response.message.content : responseText;
            pendingPlan = ParsePlan(rawResponse);

            if (pendingPlan == null)
            {
                log = "Ollama returned text, but JSON plan could not be parsed.";
                PostResult(activeJob.id, false, log, "", 0, rawResponse);
                Repaint();
                return;
            }

            if (activeJob.auto_apply)
            {
                int written = ApplyPlan(pendingPlan, activeJob);
                PostResult(activeJob.id, true, "Applied automatically.", pendingPlan.summary, written, rawResponse);
                log = "Applied job " + activeJob.id + " automatically. Files written: " + written;
                pendingPlan = null;
                activeJob = null;
            }
            else
            {
                log = "Plan ready. Review it, then apply or reject.";
            }

            Repaint();
        }

        private GeneratedPlan ParsePlan(string text)
        {
            string json = ExtractJsonObject(text);
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                return JsonUtility.FromJson<GeneratedPlan>(json);
            }
            catch
            {
                return null;
            }
        }

        private int ApplyPlan(GeneratedPlan plan, BridgeJob job)
        {
            if (plan.files == null)
            {
                return 0;
            }

            int written = 0;
            foreach (GeneratedFile file in plan.files)
            {
                string assetPath = GetSafeAssetPath(file.path, job);
                string projectRoot = Path.GetFullPath(Directory.GetCurrentDirectory());
                string fullPath = Path.GetFullPath(Path.Combine(projectRoot, assetPath));

                if (!fullPath.StartsWith(projectRoot, StringComparison.OrdinalIgnoreCase))
                {
                    Debug.LogWarning("Skipped unsafe path: " + file.path);
                    continue;
                }

                string directory = Path.GetDirectoryName(fullPath);
                if (!string.IsNullOrWhiteSpace(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllText(fullPath, file.content ?? string.Empty, new UTF8Encoding(false));
                written++;
            }

            AssetDatabase.Refresh();
            return written;
        }

        private string GetSafeAssetPath(string requestedPath, BridgeJob job)
        {
            string outputRoot = job == null || string.IsNullOrWhiteSpace(job.output_root)
                ? "Assets/AIBuilderGenerated"
                : NormalizeUnityPath(job.output_root);

            string path = NormalizeUnityPath(requestedPath);
            if (string.IsNullOrWhiteSpace(path) || Path.IsPathRooted(path) || path.Contains(".."))
            {
                path = outputRoot + "/GeneratedFile.cs";
            }

            if (!path.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
            {
                path = outputRoot + "/" + Path.GetFileName(path);
            }

            return NormalizeUnityPath(path);
        }

        private void PostResult(string jobId, bool ok, string status, string summary, int filesWritten, string raw)
        {
            if (string.IsNullOrWhiteSpace(jobId))
            {
                return;
            }

            var payload = new ResultPayload
            {
                ok = ok,
                status = status,
                summary = summary,
                files_written = filesWritten,
                raw_response = raw
            };

            string json = JsonUtility.ToJson(payload);
            byte[] body = Encoding.UTF8.GetBytes(json);
            var request = new UnityWebRequest(bridgeUrl.TrimEnd('/') + "/jobs/" + jobId + "/result", UnityWebRequest.kHttpVerbPOST);
            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            var operation = request.SendWebRequest();
            operation.completed += _ => request.Dispose();
        }

        private static string NormalizeUnityPath(string path)
        {
            return string.IsNullOrWhiteSpace(path) ? string.Empty : path.Replace('\\', '/').Trim().TrimStart('/');
        }

        private static string ExtractJsonObject(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            int start = text.IndexOf('{');
            int end = text.LastIndexOf('}');
            return start >= 0 && end > start ? text.Substring(start, end - start + 1) : string.Empty;
        }

        private void DisposeRequest()
        {
            activeRequest?.Dispose();
            activeRequest = null;
        }
    }
}
