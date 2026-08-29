using UnityEngine;

namespace CipheredEvidence.Investigation
{
    [RequireComponent(typeof(Collider))]
    public class ClueObject : MonoBehaviour
    {
        public ClueData clueData;
        public bool inspected;

        private Outline _outline;

        void Awake()
        {
            _outline = GetComponent<Outline>();
            if (_outline == null)
                _outline = GetComponentInChildren<Outline>();

            if (_outline != null)
            {
                _outline.OutlineWidth = 5f;
                _outline.enabled = true;
            }
        }

        public void OnHoverEnter()
        {
            if (_outline != null) _outline.enabled = true;
        }

        public void OnHoverExit()
        {
            if (_outline != null) _outline.enabled = true;
        }

        public void Inspect()
        {
            inspected = true;
            NotebookUI.AddEntry(clueData);
            RoomController.Instance?.NotifyClueInspected(this);
            EvidencePanelUI.Instance?.Open(clueData);
        }
    }
}