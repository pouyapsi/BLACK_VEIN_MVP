using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class BVStoryJournalController : MonoBehaviour
{
    [Header("References")]
    public GameObject journalRoot;
    public TMP_Text journalText;
    public PlayerHUDController hudController;

    [Header("Input")]
    public bool openWithJKey = true;
    public bool pauseGameWhileOpen = true;

    [Header("Runtime")]
    public List<BVStoryFileData> collectedFiles = new List<BVStoryFileData>();

    private bool isOpen;
    private float inputLockTimer;

    private void Start()
    {
        CloseJournal();
    }

    private void Update()
    {
        if (!isOpen)
        {
            if (openWithJKey && Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame)
            {
                OpenJournal();
            }

            return;
        }

        if (inputLockTimer > 0f)
        {
            inputLockTimer -= Time.unscaledDeltaTime;
            return;
        }

        if (BVInteractInput.ReadCancelPressed() ||
            (Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame))
        {
            CloseJournal();
        }
    }

    public bool AddFile(BVStoryFileData fileData)
    {
        if (fileData == null) return false;

        for (int i = 0; i < collectedFiles.Count; i++)
        {
            if (collectedFiles[i] != null && collectedFiles[i].fileId == fileData.fileId)
            {
                return false;
            }
        }

        collectedFiles.Add(fileData);
        BVHudUtility.ShowSystemMessage(hudController, "File added: " + fileData.title, 2f);
        RefreshJournalText();

        return true;
    }

    public void OpenJournal()
    {
        isOpen = true;
        inputLockTimer = 0.15f;

        if (journalRoot != null) journalRoot.SetActive(true);
        if (pauseGameWhileOpen) Time.timeScale = 0f;

        RefreshJournalText();
    }

    public void CloseJournal()
    {
        isOpen = false;

        if (journalRoot != null) journalRoot.SetActive(false);
        if (pauseGameWhileOpen) Time.timeScale = 1f;
    }

    public void RefreshJournalText()
    {
        if (journalText == null) return;

        if (collectedFiles.Count == 0)
        {
            journalText.text = "FILES\n\nNo files collected.\n\nJ / ESC = Close";
            return;
        }

        string text = "FILES\n\n";

        for (int i = 0; i < collectedFiles.Count; i++)
        {
            BVStoryFileData file = collectedFiles[i];
            if (file == null) continue;

            text += (i + 1) + ". " + file.title + "\n";

            if (!string.IsNullOrWhiteSpace(file.author))
            {
                text += "   By: " + file.author + "\n";
            }

            text += "   " + file.body + "\n\n";
        }

        text += "J / ESC = Close";
        journalText.text = text;
    }
}
