using UnityEngine;

namespace CipheredEvidence.Investigation
{
    public class TypewriterTrigger : MonoBehaviour
    {
        public static bool PlayerNearTypewriter { get; private set; }
        public GameObject interactHint;
        private bool _playerNear;

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            _playerNear = true;
            PlayerNearTypewriter = true;
            if (interactHint != null) interactHint.SetActive(true);
        }

        void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            _playerNear = false;
            PlayerNearTypewriter = false;
            if (interactHint != null) interactHint.SetActive(false);
        }

        void OnDestroy() => PlayerNearTypewriter = false;
        void OnDisable() => PlayerNearTypewriter = false;

        void Update()
        {
            if (_playerNear && Input.GetKeyDown(KeyCode.E))
            {
                 if (TypewriterPuzzle.Instance != null && TypewriterPuzzle.Instance.IsOpen)
                 return; // панель уже открыта — не реагируем на E
                TypewriterPuzzle.Instance?.OpenPanel();
            }
        }
    }
}