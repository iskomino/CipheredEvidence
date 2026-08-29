using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using CipheredEvidence.Investigation;

namespace CipheredEvidence.Core
{
    public class FPSInvestigator : MonoBehaviour
    {
        [Header("Движение")]
        public float moveSpeed = 4f;
        public float mouseSensitivity = 2f;

        [Header("Мобильное управление")]
        public Joystick joystick;
        public Button interactButton;
        public float touchSensitivity = 0.15f;

        [Header("Raycast")]
        public float interactDistance = 3f;
        public LayerMask interactMask = ~0;

        [Header("Прицел")]
        public GameObject crosshair;

        [Header("Звук шагов")]
        public AudioSource footstepSource;
        public float stepInterval = 0.5f;

        private float _stepTimer;

        private CharacterController _cc;
        private Transform _cam;

        private float _xRotation;
        private ClueObject _currentHovered;

        // Палец камеры
        private int _cameraFingerId = -1;
        private Vector2 _lastCameraTouchPosition;

        void Awake()
        {
            _cc = GetComponent<CharacterController>();

            _cam = transform.Find("PlayerCamera");

            if (_cam == null)
                _cam = GetComponentInChildren<Camera>()?.transform;

            // Подключаем кнопку INTERACT
            if (interactButton != null)
{
    interactButton.onClick.AddListener(MobileInteract);
}

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Update()
        {
            // =====================================================
            // ПОБЕДА
            // =====================================================

            if (TypewriterPuzzle.Instance != null &&
                TypewriterPuzzle.Instance.VictoryShown)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

                if (crosshair != null)
                    crosshair.SetActive(false);

                StopFootsteps();
                ClearHover();

                return;
            }

            // =====================================================
            // ESC
            // =====================================================

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                PasswordLockPuzzle.Instance?.ClosePanel();
                TypewriterPuzzle.Instance?.ClosePanel();
                EvidencePanelUI.Instance?.Close();
            }

            // =====================================================
            // ПАНЕЛИ
            // =====================================================

            bool anyPanelOpen =
                (EvidencePanelUI.Instance != null &&
                 EvidencePanelUI.Instance.IsOpen) ||

                (PasswordLockPuzzle.Instance != null &&
                 PasswordLockPuzzle.Instance.IsOpen) ||

                (TypewriterPuzzle.Instance != null &&
                 TypewriterPuzzle.Instance.IsOpen) ||

                (NotebookUI.Instance != null &&
                 NotebookUI.Instance.IsOpen);

            if (crosshair != null)
                crosshair.SetActive(!anyPanelOpen);

            if (anyPanelOpen)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

                ClearHover();
                StopFootsteps();

                return;
            }

            // =====================================================
            // ДВИЖЕНИЕ
            // =====================================================

            Move();

            // =====================================================
            // КАМЕРА
            // =====================================================

            if (Application.isMobilePlatform)
                RotateCameraTouch();
            else
                RotateCameraMouse();

            // =====================================================
            // ОБЪЕКТ ПЕРЕД ИГРОКОМ
            // =====================================================

            HandleRaycast();

            // =====================================================
            // ТАП ПО ОБЪЕКТУ = ЛКМ
            // =====================================================

            if (Application.isMobilePlatform)
                HandleMobileTap();
        }

        // =========================================================
        // КАМЕРА ПК
        // =========================================================

        void RotateCameraMouse()
        {
            float mouseX =
                Input.GetAxis("Mouse X") * mouseSensitivity;

            float mouseY =
                Input.GetAxis("Mouse Y") * mouseSensitivity;

            _xRotation -= mouseY;

            _xRotation =
                Mathf.Clamp(_xRotation, -80f, 80f);

            if (_cam != null)
            {
                _cam.localRotation =
                    Quaternion.Euler(
                        _xRotation,
                        0f,
                        0f
                    );
            }

            transform.Rotate(
                Vector3.up * mouseX
            );
        }

        // =========================================================
        // КАМЕРА ТЕЛЕФОН
        // =========================================================

        void RotateCameraTouch()
        {
            if (Input.touchCount == 0)
            {
                _cameraFingerId = -1;
                return;
            }

            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);

                // Начало касания
                if (touch.phase == TouchPhase.Began)
                {
                    // UI не управляет камерой
                    if (IsTouchOverUI(touch.position))
                        continue;

                    // Левая часть экрана = джойстик
                    if (touch.position.x <
                        Screen.width * 0.35f)
                        continue;

                    // Правая часть = камера
                    _cameraFingerId =
                        touch.fingerId;

                    _lastCameraTouchPosition =
                        touch.position;
                }

                // Движение пальца
                if (touch.fingerId == _cameraFingerId)
                {
                    if (touch.phase == TouchPhase.Moved)
                    {
                        Vector2 delta =
                            touch.position -
                            _lastCameraTouchPosition;

                        _lastCameraTouchPosition =
                            touch.position;

                        float mouseX =
                            delta.x * touchSensitivity;

                        float mouseY =
                            delta.y * touchSensitivity;

                        _xRotation -= mouseY;

                        _xRotation =
                            Mathf.Clamp(
                                _xRotation,
                                -80f,
                                80f
                            );

                        if (_cam != null)
                        {
                            _cam.localRotation =
                                Quaternion.Euler(
                                    _xRotation,
                                    0f,
                                    0f
                                );
                        }

                        transform.Rotate(
                            Vector3.up * mouseX
                        );
                    }

                    if (touch.phase == TouchPhase.Ended ||
                        touch.phase == TouchPhase.Canceled)
                    {
                        _cameraFingerId = -1;
                    }
                }
            }
        }

        // =========================================================
        // ПРОВЕРКА UI
        // =========================================================

        bool IsTouchOverUI(Vector2 position)
        {
            if (EventSystem.current == null)
                return false;

            PointerEventData data =
                new PointerEventData(
                    EventSystem.current
                );

            data.position = position;

            var results =
                new System.Collections.Generic.List<RaycastResult>();

            EventSystem.current.RaycastAll(
                data,
                results
            );

            return results.Count > 0;
        }

        // =========================================================
        // ДВИЖЕНИЕ
        // =========================================================

        void Move()
        {
            float h;
            float v;

            // Если джойстик подключён —
            // используем его.
            if (joystick != null)
            {
                h = joystick.Horizontal;
                v = joystick.Vertical;
            }
            else
            {
                // ПК WASD
                h = Input.GetAxis("Horizontal");
                v = Input.GetAxis("Vertical");
            }

            Vector3 dir =
                transform.right * h +
                transform.forward * v;

            dir.y = -2f;

            _cc.Move(
                dir *
                moveSpeed *
                Time.deltaTime
            );

            // =====================================================
            // ШАГИ
            // =====================================================

            bool isMoving =
                Mathf.Abs(h) > 0.1f ||
                Mathf.Abs(v) > 0.1f;

            if (isMoving)
            {
                _stepTimer -= Time.deltaTime;

                if (_stepTimer <= 0f)
                {
                    if (footstepSource != null &&
                        !footstepSource.isPlaying)
                    {
                        footstepSource.Play();
                    }

                    _stepTimer = stepInterval;
                }
            }
            else
            {
                StopFootsteps();
                _stepTimer = 0f;
            }
        }

        // =========================================================
        // RAYCAST
        // =========================================================

        void HandleRaycast()
        {
            if (_cam == null)
                return;

            Ray ray =
                new Ray(
                    _cam.position,
                    _cam.forward
                );

            bool hit =
                Physics.Raycast(
                    ray,
                    out RaycastHit info,
                    interactDistance,
                    interactMask
                );

            ClueObject target =
                hit
                    ? info.collider
                        .GetComponentInParent<ClueObject>()
                    : null;

            // Hover
            if (target != _currentHovered)
            {
                _currentHovered?.OnHoverExit();

                _currentHovered = target;

                _currentHovered?.OnHoverEnter();
            }

            // ПК ЛКМ
            if (target != null &&
                Input.GetMouseButtonDown(0))
            {
                target.Inspect();
            }

            // ПК E
            if (target != null &&
                Input.GetKeyDown(KeyCode.E))
            {
                target.Inspect();
            }
        }

        // =========================================================
        // ТАП ПО ОБЪЕКТУ = ЛКМ
        // =========================================================

        void HandleMobileTap()
        {
            if (Input.touchCount == 0)
                return;

            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);

                if (touch.phase != TouchPhase.Began)
                    continue;

                // Левая часть = джойстик
                if (touch.position.x <
                    Screen.width * 0.35f)
                    continue;

                // UI не считается объектом
                if (IsTouchOverUI(touch.position))
                    continue;

                Camera cam = _cam.GetComponent<Camera>();

if (cam == null)
    return;

Ray ray = cam.ScreenPointToRay(touch.position);

                if (Physics.Raycast(
                    ray,
                    out RaycastHit hit,
                    interactDistance,
                    interactMask))
                {
                    ClueObject target =
                        hit.collider
                            .GetComponentInParent<ClueObject>();

                    if (target != null)
                    {
                        target.Inspect();
                    }
                }
            }
        }

        // =========================================================
        // INTERACT = E
        // =========================================================

        public void MobileInteract()
{
    Ray ray = new Ray(
        _cam.position,
        _cam.forward
    );

    if (Physics.Raycast(
        ray,
        out RaycastHit hit,
        interactDistance,
        interactMask))
    {
        ClueObject target =
            hit.collider.GetComponentInParent<ClueObject>();

        if (target != null)
        {
            target.Inspect();
        }
    }
}

        // =========================================================
        // ШАГИ
        // =========================================================

        void StopFootsteps()
        {
            if (footstepSource != null &&
                footstepSource.isPlaying)
            {
                footstepSource.Stop();
            }
        }

        // =========================================================
        // CLEAR
        // =========================================================

        void ClearHover()
        {
            _currentHovered?.OnHoverExit();
            _currentHovered = null;
        }

        public void OnPanelClosed()
        {
        }
    }
}