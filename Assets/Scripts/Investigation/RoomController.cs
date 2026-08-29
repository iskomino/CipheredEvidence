using System.Collections.Generic;
using UnityEngine;
using CipheredEvidence.AIAudit;
using CipheredEvidence.UI;

namespace CipheredEvidence.Investigation
{
    /// <summary>
    /// One instance per room scene (The Tycoon's Study, Chemical Laboratory, etc.).
    /// Resets the AI Audit uses on room start and tracks investigation progress
    /// so the Accusation button unlocks once enough clues have been inspected.
    /// </summary>
    public class RoomController : MonoBehaviour
    {
        public static RoomController Instance { get; private set; }

        [Header("Room Setup")]
        public string roomName = "The Tycoon's Study";
        public List<ClueObject> cluesInRoom = new List<ClueObject>();

        [Header("Accusation Gate")]
        [Tooltip("Unlock the accusation UI once this many clues have been inspected.")]
        public int cluesRequiredForAccusation = 3;

        public int InspectedCount { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            AIAuditSystem.Instance?.ResetForNewRoom();
        }

        public void NotifyClueInspected(ClueObject clue)
        {
            InspectedCount = 0;
            foreach (var c in cluesInRoom)
            {
                if (c.inspected) InspectedCount++;
            }

            if (InspectedCount >= cluesRequiredForAccusation)
            {
                AccusationUI.Instance?.EnableAccusationButton();
            }
        }
    }
}
