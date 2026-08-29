using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CipheredEvidence.Core;

namespace CipheredEvidence.Investigation
{
    public class PasswordLockPuzzle : MonoBehaviour
    {
        public static PasswordLockPuzzle Instance { get; private set; }
        public bool IsOpen { get; private set; }

        [Header("Setup")]
        public GameObject panelRoot;
        public TMP_InputField passwordInput;
        public Button submitButton;
        public Button cancelButton;
        public string correctPassword = "542";

        [Header("Следующая сцена")]
        public string nextSceneName = "Room2_Lab";

        [Header("Feedback")]
        public TMP_Text feedbackText;
        public GameObject unlockedContent;

        [Header("Звук")]
        public AudioClip openSound;
        public AudioClip successSound;

        private bool _unlocked;

        void Awake()
        {
            Instance = this;
            if (panelRoot != null) panelRoot.SetActive(false);
            if (unlockedContent != null) unlockedContent.SetActive(false);
        }

        void Start()
        {
            if (submitButton != null) submitButton.onClick.AddListener(TrySubmit);
            if (cancelButton != null) cancelButton.onClick.AddListener(ClosePanel);
        }

        public void OpenPanel()
        {
            if (_unlocked) return;

            if (openSound != null && Camera.main != null)
                AudioSource.PlayClipAtPoint(openSound, Camera.main.transform.position);

            if (panelRoot != null) panelRoot.SetActive(true);
            if (feedbackText != null) feedbackText.text = string.Empty;
            if (passwordInput != null) passwordInput.text = string.Empty;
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
            if (passwordInput == null) return;
            string entered = passwordInput.text.Trim();

            if (string.Equals(entered, correctPassword, System.StringComparison.OrdinalIgnoreCase))
            {
                _unlocked = true;
                if (feedbackText != null) feedbackText.text = "ACCESS GRANTED";
                if (unlockedContent != null) unlockedContent.SetActive(true);
                if (successSound != null && Camera.main != null)
                    AudioSource.PlayClipAtPoint(successSound, Camera.main.transform.position);
                StartCoroutine(LoadNextRoom());
                ClosePanel();
            }
            else
            {
                TimerSystem.Instance?.ApplyPenalty(
                    TimerSystem.Instance.wrongPasswordPenalty,
                    "Wrong password");
                if (feedbackText != null) feedbackText.text = "ACCESS DENIED  -00:30";
            }
        }

        private System.Collections.IEnumerator LoadNextRoom()
        {
            yield return new UnityEngine.WaitForSeconds(2f);
            UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
        }
    }
}