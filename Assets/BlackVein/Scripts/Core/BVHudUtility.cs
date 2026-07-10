using System;
using System.Reflection;
using UnityEngine;

public static class BVHudUtility
{
    public static void ShowSystemMessage(PlayerHUDController hud, string message, float duration = 2f)
    {
        if (hud == null || string.IsNullOrWhiteSpace(message)) return;
        hud.ShowSystemMessage(message, duration);
    }

    public static void ShowPrompt(PlayerHUDController hud, string prompt)
    {
        if (hud == null || string.IsNullOrWhiteSpace(prompt)) return;
        hud.ShowInteractionPrompt(prompt);
    }

    public static void HidePrompt(PlayerHUDController hud)
    {
        if (hud == null) return;
        hud.HideInteractionPrompt();
    }

    public static void SetObjectiveText(PlayerHUDController hud, string objectiveText, float fallbackMessageDuration = 3f)
    {
        if (hud == null || string.IsNullOrWhiteSpace(objectiveText)) return;

        string[] methodNames = { "SetObjectiveText", "SetObjective", "UpdateObjectiveText", "UpdateObjective", "ShowObjective" };
        Type hudType = hud.GetType();

        for (int i = 0; i < methodNames.Length; i++)
        {
            MethodInfo method = hudType.GetMethod(methodNames[i], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (method == null) continue;

            ParameterInfo[] parameters = method.GetParameters();

            try
            {
                if (parameters.Length == 1 && parameters[0].ParameterType == typeof(string))
                {
                    method.Invoke(hud, new object[] { objectiveText });
                    return;
                }

                if (parameters.Length == 2 &&
                    parameters[0].ParameterType == typeof(string) &&
                    parameters[1].ParameterType == typeof(float))
                {
                    method.Invoke(hud, new object[] { objectiveText, fallbackMessageDuration });
                    return;
                }
            }
            catch
            {
            }
        }

        hud.ShowSystemMessage("Objective: " + objectiveText, fallbackMessageDuration);
    }
}
