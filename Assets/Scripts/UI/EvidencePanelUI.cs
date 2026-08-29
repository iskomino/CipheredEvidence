using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CipheredEvidence.AIAudit;

namespace CipheredEvidence.Investigation
{
    public class EvidencePanelUI : MonoBehaviour
    {
        public static EvidencePanelUI Instance { get; private set; }

        [Header("Панель")]
        public GameObject panelRoot;
        public Button closeButton;

        [Header("Вкладки")]
        public Button evidenceTabButton;
        public Button aiTabButton;
        public GameObject evidenceTabContent;
        public GameObject aiTabContent;

        [Header("Evidence вкладка")]
        public TMP_Text titleText;
        public TMP_Text descriptionText;
        public TMP_Text observationsText;

        [Header("AI вкладка")]
        public TMP_Text aiStatusText;
        public TMP_Text aiResultText;
        public TMP_Text aiUsesText;
        public Button aiAuditButton;

        [Header("Звук")]
        public AudioClip openSound;

        public bool IsOpen { get; private set; }
        private ClueData _currentClue;
        private bool _aiAlreadyRun;

        void Awake()
        {
            Instance = this;
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        void Start()
        {
            closeButton?.onClick.AddListener(Close);
            evidenceTabButton?.onClick.AddListener(ShowEvidenceTab);
            aiTabButton?.onClick.AddListener(ShowAITab);
            aiAuditButton?.onClick.AddListener(RunAudit);

            if (AIAuditSystem.Instance != null)
            {
                AIAuditSystem.Instance.OnUsesChanged += (r, t) =>
                {
                    if (aiUsesText != null)
                        aiUsesText.text = $"{r} tries left";
                    if (aiAuditButton != null)
                        aiAuditButton.interactable = r > 0;
                };
            }
        }

        public void Open(ClueData clue)
        {
            if (clue == null) return;

            if (openSound != null && Camera.main != null)
                AudioSource.PlayClipAtPoint(openSound, Camera.main.transform.position);

            _currentClue = clue;
            _aiAlreadyRun = false;

            if (titleText != null) titleText.text = clue.title;
            if (descriptionText != null) descriptionText.text = clue.description;
            if (observationsText != null)
            {
                observationsText.text = "";
                foreach (var o in clue.observations)
                    observationsText.text += $"• {o}\n";
            }

            if (aiStatusText != null) aiStatusText.text = "Press AI AUDIT to analyze";
            if (aiResultText != null) aiResultText.text = "";
            if (aiUsesText != null)
            {
                int r = AIAuditSystem.Instance?.UsesRemaining ?? 0;
                aiUsesText.text = $"{r} tries left";
            }

            ShowEvidenceTab();
            if (panelRoot != null) panelRoot.SetActive(true);
            IsOpen = true;
        }

        public void Close()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
            IsOpen = false;
            _currentClue = null;
        }

        void ShowEvidenceTab()
        {
            if (evidenceTabContent != null) evidenceTabContent.SetActive(true);
            if (aiTabContent != null) aiTabContent.SetActive(false);
        }

        void ShowAITab()
        {
            if (evidenceTabContent != null) evidenceTabContent.SetActive(false);
            if (aiTabContent != null) aiTabContent.SetActive(true);
        }

        void RunAudit()
        {
            if (_currentClue == null) return;
            if (!AIAuditSystem.Instance.CanAudit()) return;
            if (_aiAlreadyRun) return;
            _aiAlreadyRun = true;

            AIAuditSystem.Instance.RunAudit(_currentClue);
            StartCoroutine(ShowAIResult(_currentClue));
            ShowAITab();
        }

        IEnumerator ShowAIResult(ClueData clue)
        {
            float t = 0f;
            string[] dots = { "Analyzing.", "Analyzing..", "Analyzing..." };
            int i = 0;
            while (t < clue.aiThinkingTime)
            {
                if (aiStatusText != null)
                    aiStatusText.text = dots[i % 3];
                i++;
                t += 0.5f;
                yield return new WaitForSeconds(0.5f);
            }

            if (aiStatusText != null)
                aiStatusText.text = clue.isPlanted ? "⚠ AI say:" : "✓ AI say:";

            if (aiResultText != null)
            {
                aiResultText.text = clue.aiAnalysisText;
                aiResultText.color = clue.isPlanted ? Color.red : Color.green;
            }
        }
    }
}