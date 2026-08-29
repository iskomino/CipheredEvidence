using UnityEngine;
using UnityEngine.SceneManagement;

namespace CipheredEvidence.Investigation
{
    public class EntranceTrigger : MonoBehaviour
    {
        public static bool PlayerNearEntrance { get; private set; }
        public GameObject interactHint;
        public string sceneToLoad = "Room1_LivingRoom";
        private bool _playerNear;

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            _playerNear = true;
            PlayerNearEntrance = true;
            if (interactHint != null) interactHint.SetActive(true);
        }

        void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            _playerNear = false;
            PlayerNearEntrance = false;
            if (interactHint != null) interactHint.SetActive(false);
        }

        void OnDestroy() => PlayerNearEntrance = false;
        void OnDisable() => PlayerNearEntrance = false;

        void Update()
        {
            if (_playerNear && Input.GetKeyDown(KeyCode.E))
                SceneManager.LoadScene(sceneToLoad);
        }
    }
}