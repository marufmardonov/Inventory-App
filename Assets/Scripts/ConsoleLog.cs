using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ConsoleLog : MonoBehaviour
{
    public static ConsoleLog Instance { get; private set; }

    [Header("Log Line References")]
    [SerializeField] private TextMeshProUGUI line1;
    [SerializeField] private TextMeshProUGUI line2;
    [SerializeField] private TextMeshProUGUI line3;

    [Header("Colors")]
    [SerializeField] private Color successColor = new Color(0.24f, 0.86f, 0.52f);
    [SerializeField] private Color errorColor   = new Color(0.8f,  0.27f, 0.27f);
    [SerializeField] private Color infoColor    = new Color(0f,    0.78f, 1f);
    [SerializeField] private Color defaultColor = new Color(0.23f, 0.44f, 0.38f);

    private readonly List<(string text, LogType type)> logHistory
        = new List<(string, LogType)>();

    public enum LogType { Default, Success, Error, Info }
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        ClearLines();
        Log("[System] Inventory initialized.", LogType.Info);
    }

    // =================== Public API =============================

    // true = success, false = error
    public void Log(string message, bool success = true)
    {
        LogType type = success ? LogType.Success : LogType.Error;
        Log(message, type);
    }

    public void Log(string message, LogType type)
    {
        // Showing also unity console
        if (type == LogType.Error)
            Debug.LogWarning(message);
        else
            Debug.Log(message);

        // Handling multiline messages
        string[] lines = message.Split('\n');
        foreach (string line in lines)
        {
            string trimmed = line.Trim();
            if (string.IsNullOrEmpty(trimmed)) continue;

            logHistory.Insert(0, (trimmed, type));
        }

        // Keeping history bounded
        if (logHistory.Count > 20)
            logHistory.RemoveRange(20, logHistory.Count - 20);

        RefreshLines();
    }

    // ================== Rendering =========================

    private void RefreshLines()
    {
        TextMeshProUGUI[] lineRefs = { line1, line2, line3 };

        for (int i = 0; i < lineRefs.Length; i++)
        {
            if (i < logHistory.Count)
            {
                lineRefs[i].gameObject.SetActive(true);
                lineRefs[i].text = logHistory[i].text;
                lineRefs[i].color = GetColor(logHistory[i].type);
            }
            else
            {
                lineRefs[i].gameObject.SetActive(false);
            }
        }
    }

    private void ClearLines()
    {
        if (line1) line1.gameObject.SetActive(false);
        if (line2) line2.gameObject.SetActive(false);
        if (line3) line3.gameObject.SetActive(false);
    }

    private Color GetColor(LogType type)
    {
        switch (type)
        {
            case LogType.Success: return successColor;
            case LogType.Error: return errorColor;
            case LogType.Info: return infoColor;
            default: return defaultColor;
        }
    }
}
