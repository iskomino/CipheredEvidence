using UnityEngine;
using TMPro;
using System.Collections.Generic;

namespace CipheredEvidence.Investigation
{
    public class NotebookUI : MonoBehaviour
    {
        public static NotebookUI Instance { get; private set; }
        public bool IsOpen { get; private set; }

        [Header("UI")]
        public GameObject panelRoot;
        public TMP_Text notebookContent;

        // Статический список сохраняется между сценами
        private static readonly List<string> _entries = new List<string>();

        void Awake()
        {
            Instance = this;
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.N))
            {
                if (IsOpen) Close();
                else Open();
            }

            if (Input.GetKeyDown(KeyCode.Escape) && IsOpen)
                Close();
        }

        public static void AddEntry(ClueData clue)
        {
            if (clue == null) return;
            string entry = $"• {clue.title}\n  {clue.description}\n";
            if (!_entries.Contains(entry))
            {
                _entries.Add(entry);
                Debug.Log($"Notebook: added {clue.title}, total entries: {_entries.Count}");
            }
        }

        public void Open()
        {
            if (panelRoot != null) panelRoot.SetActive(true);
            IsOpen = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            RefreshContent();
        }

        public void Close()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
            IsOpen = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void RefreshContent()
        {
            if (notebookContent == null) return;

            if (_entries.Count == 0)
            {
                notebookContent.text = "No evidence collected yet.\nExamine objects to add notes.";
                return;
            }

            notebookContent.text = "";
            foreach (var entry in _entries)
                notebookContent.text += entry + "\n";
        }
    }
}