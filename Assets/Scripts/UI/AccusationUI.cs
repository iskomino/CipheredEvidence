using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CipheredEvidence.Core;

namespace CipheredEvidence.UI
{
    /// <summary>
    /// "FALSE ACCUSATION: -15 minutes" mechanic.
    /// Unlocks once RoomController reports enough clues inspected.
    /// Wrong guesses apply a TimerSystem penalty and let the player keep trying;
    /// a correct guess shows the success panel.
    /// </summary>
    public class AccusationUI : MonoBehaviour
    {
        public static AccusationUI Instance { get; private set; }

        [System.Serializable]
        public class Suspect
        {
            public string suspectName;
            public Button selectButton;
        }

        [Header("Setup")]
        public GameObject panelRoot;
        public Button openAccusationButton;
        public Suspect[] suspects;

        [Tooltip("Must match one of the suspectName entries above exactly.")]
        public string correctSuspectName = "Amelia Abbasova";

        [Header("Feedback")]
        public TMP_Text resultText;
        public GameObject successPanel;

        private void Awake()
        {
            Instance = this;
            if (panelRoot != null) panelRoot.SetActive(false);
            if (successPanel != null) successPanel.SetActive(false);

            if (openAccusationButton != null)
            {
                openAccusationButton.interactable = false;
                openAccusationButton.onClick.AddListener(OpenPanel);
            }
        }

        private void Start()
        {
            foreach (var s in suspects)
            {
                if (s.selectButton == null) continue;
                string nameCopy = s.suspectName; // avoid foreach closure capture bug
                s.selectButton.onClick.AddListener(() => Accuse(nameCopy));
            }
        }

        /// <summary>Called by RoomController once enough clues have been inspected.</summary>
        public void EnableAccusationButton()
        {
            if (openAccusationButton != null) openAccusationButton.interactable = true;
        }

        private void OpenPanel()
        {
            if (panelRoot != null) panelRoot.SetActive(true);
            TimerSystem.Instance?.Pause();
        }

        private void Accuse(string suspectName)
        {
            bool correct = suspectName == correctSuspectName;

            if (correct)
            {
                if (panelRoot != null) panelRoot.SetActive(false);
                if (successPanel != null) successPanel.SetActive(true);
                if (resultText != null) resultText.text = $"CASE CLOSED: {suspectName} is guilty.";
                // TimerSystem stays paused — demo complete.
            }
            else
            {
                TimerSystem.Instance?.ApplyPenalty(
                    TimerSystem.Instance.falseAccusationPenalty,
                    "False accusation");

                if (resultText != null)
                    resultText.text = $"WRONG. {suspectName} is not the killer.  -15:00";

                TimerSystem.Instance?.Resume();
                if (panelRoot != null) panelRoot.SetActive(false);
            }
        }
    }
}
