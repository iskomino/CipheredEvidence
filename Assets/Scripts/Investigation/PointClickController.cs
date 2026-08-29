using UnityEngine;

namespace CipheredEvidence.Investigation
{
    /// <summary>
    /// "TACTILE POINT-AND-CLICK" — raycasts from the mouse cursor into the scene,
    /// highlights ClueObjects on hover, and inspects them on click.
    ///
    /// Setup note: in Edit > Project Settings > Player > Active Input Handling,
    /// set this to "Both" or "Input Manager (Old)" so Input.mousePosition works.
    /// </summary>
    public class PointClickController : MonoBehaviour
    {
        [Tooltip("The first-person investigation camera. Defaults to Camera.main.")]
        public Camera investigationCamera;

        public float maxRayDistance = 50f;
        public LayerMask clueLayerMask = ~0; // everything by default

        private ClueObject _hovered;

        private void Awake()
        {
            if (investigationCamera == null) investigationCamera = Camera.main;
        }

        private void Update()
        {
            // Don't process world clicks while an evidence panel is open.
            if (EvidencePanelUI.Instance != null && EvidencePanelUI.Instance.IsOpen)
            {
                ClearHover();
                return;
            }

            Ray ray = investigationCamera.ScreenPointToRay(Input.mousePosition);
            bool didHit = Physics.Raycast(ray, out RaycastHit hit, maxRayDistance, clueLayerMask);

            ClueObject current = (didHit)
                ? hit.collider.GetComponentInParent<ClueObject>()
                : null;

            if (current != _hovered)
            {
                _hovered?.OnHoverExit();
                _hovered = current;
                _hovered?.OnHoverEnter();
            }

            if (_hovered != null && Input.GetMouseButtonDown(0))
            {
                _hovered.Inspect();
            }
        }

        private void ClearHover()
        {
            if (_hovered != null)
            {
                _hovered.OnHoverExit();
                _hovered = null;
            }
        }
    }
}
