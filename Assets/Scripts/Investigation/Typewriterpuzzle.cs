using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CipheredEvidence.Core;

namespace CipheredEvidence.Investigation
{
    public class TypewriterPuzzle : MonoBehaviour
    {
        public static TypewriterPuzzle Instance { get; private set; }
        public bool IsOpen { get; private set; }

        public bool VictoryShown => victoryPanel != null && victoryPanel.activeSelf;

        [Header("Setup")]
        public GameObject panelRoot;
        public TMP_InputField nameInput;
        public Button submitButton;
        public TMP_Text feedbackText;
        public TMP_Text hintText;
        public GameObject victoryPanel;

        [Header("Звук")]
        public AudioClip openSound;
        public AudioClip successSound;

        private const string CORRECT_NAME = "AMELIA";
        private bool _solved;

        void Awake()
        {
            Instance = this;
            if (panelRoot != null) panelRoot.SetActive(false);
            if (victoryPanel != null) victoryPanel.SetActive(false);
        }

        void Start()
        {
            if (submitButton != null)
                submitButton.onClick.AddListener(TrySubmit);
        }

        public void OpenPanel()
        {
            if (_solved) return;

            if (openSound != null && Camera.main != null)
                AudioSource.PlayClipAtPoint(openSound, Camera.main.transform.position);

            if (panelRoot != null) panelRoot.SetActive(true);
            if (nameInput != null) nameInput.text = string.Empty;
            if (feedbackText != null) feedbackText.text = string.Empty;
            IsOpen = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void ClosePanel()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
            IsOpen = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void TrySubmit()
        {
            if (nameInput == null) return;
            string entered = nameInput.text.Trim().ToUpper();

            if (entered == CORRECT_NAME)
            {
                _solved = true;
                ClosePanel();
                if (victoryPanel != null) victoryPanel.SetActive(true);
                if (successSound != null && Camera.main != null)
                    AudioSource.PlayClipAtPoint(successSound, Camera.main.transform.position);
                TimerSystem.Instance?.Pause();
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                TimerSystem.Instance?.ApplyPenalty(
                    TimerSystem.Instance.falseAccusationPenalty,
                    "Wrong name");
                if (feedbackText != null)
                    feedbackText.text = $"WRONG. '{entered}' is not the killer.  -15:00";
            }
        }
    }
}