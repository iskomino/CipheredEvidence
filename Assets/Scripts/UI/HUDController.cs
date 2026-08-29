using UnityEngine;
using TMPro;
using CipheredEvidence.Core;
using CipheredEvidence.AIAudit;

namespace CipheredEvidence.UI
{
    /// <summary>
    /// The persistent HUD: "TIME REMAINING: 22:47" clock (turns red under warning
    /// threshold), the "AI USES REMAINING: 2/3" counter, and a brief popup whenever
    /// a time penalty is applied ("False accusation: -15:00").
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Timer")]
        public TMP_Text timerText;
        public Color normalColor = Color.white;
        public Color warningColor = Color.red;
        public float warningThreshold = 60f;

        [Header("AI Uses")]
        public TMP_Text aiUsesText;

        [Header("Penalty Popup")]
        public GameObject penaltyPopup;
        public TMP_Text penaltyPopupText;
        public float penaltyPopupDuration = 2f;

        private float _popupTimer;

        private void Start()
        {
            if (TimerSystem.Instance != null)
            {
                TimerSystem.Instance.OnTimeChanged += UpdateTimerDisplay;
                TimerSystem.Instance.OnPenaltyApplied += ShowPenaltyPopup;
                UpdateTimerDisplay(TimerSystem.Instance.TimeRemaining);
            }

            if (AIAuditSystem.Instance != null)
            {
                AIAuditSystem.Instance.OnUsesChanged += UpdateAIUsesDisplay;
                UpdateAIUsesDisplay(AIAuditSystem.Instance.UsesRemaining, AIAuditSystem.Instance.UsesPerRoom);
            }

            if (penaltyPopup != null) penaltyPopup.SetActive(false);
        }

        private void Update()
        {
            if (_popupTimer <= 0f) return;

            _popupTimer -= Time.deltaTime;
            if (_popupTimer <= 0f && penaltyPopup != null)
            {
                penaltyPopup.SetActive(false);
            }
        }

        private void UpdateTimerDisplay(float timeRemaining)
        {
            if (timerText == null) return;
            timerText.text = TimerSystem.Format(timeRemaining);
            timerText.color = timeRemaining <= warningThreshold ? warningColor : normalColor;
        }

        private void UpdateAIUsesDisplay(int remaining, int total)
        {
            if (aiUsesText == null) return;
            aiUsesText.text = $"AI USES REMAINING: {remaining} / {total}";
        }

        private void ShowPenaltyPopup(float amount, string reason)
        {
            if (penaltyPopup == null || penaltyPopupText == null) return;
            penaltyPopupText.text = $"{reason}: -{TimerSystem.Format(amount)}";
            penaltyPopup.SetActive(true);
            _popupTimer = penaltyPopupDuration;
        }
    }
}
