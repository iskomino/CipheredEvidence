using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

namespace CipheredEvidence.Core
{
    public class MainMenu : MonoBehaviour
    {
        public Button startButton;
        public Button quitButton;
        public string firstScene = "Courtyard";

        void Start()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (startButton != null) startButton.onClick.AddListener(() => SceneManager.LoadScene(firstScene));
            if (quitButton != null) quitButton.onClick.AddListener(() => {
                Application.Quit();
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#endif
            });
        }
    }
}