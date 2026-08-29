using UnityEngine;

namespace CipheredEvidence.Investigation
{
    public class DoorTrigger : MonoBehaviour
    {
        public static bool PlayerNearDoor { get; private set; }

        public GameObject doorCodeButton;
        public PasswordLockPuzzle lockPuzzle;

        private bool _playerNear;

        void OnEnable()
        {
            PlayerNearDoor = false;
        }

        void OnDestroy()
        {
            PlayerNearDoor = false;
        }

        void OnDisable()
        {
            PlayerNearDoor = false;
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            _playerNear = true;
            PlayerNearDoor = true;
            if (doorCodeButton != null) doorCodeButton.SetActive(true);
        }

        void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            _playerNear = false;
            PlayerNearDoor = false;
            if (doorCodeButton != null) doorCodeButton.SetActive(false);
        }

        void Update()
        {
            if (_playerNear && Input.GetKeyDown(KeyCode.E))
                lockPuzzle?.OpenPanel();
        }
    }
}