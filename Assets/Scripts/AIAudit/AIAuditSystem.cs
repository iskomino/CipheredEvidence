using System;
using System.Collections;
using UnityEngine;
using CipheredEvidence.Investigation;

namespace CipheredEvidence.AIAudit
{
    /// <summary>
    /// "AI INDICATOR BUTTON" + "LIMITED AI USES" mechanic.
    /// Audits a clue and reports whether it's real or planted.
    /// Uses reset each time a new room is entered (RoomController calls ResetForNewRoom).
    /// </summary>
    public class AIAuditSystem : MonoBehaviour
    {
        public static AIAuditSystem Instance { get; private set; }

        [Header("Settings")]
        [Tooltip("How many AI audits are available per room.")]
        public int usesPerRoom = 3;

        [Tooltip("How long the 'analyzing' animation takes, in seconds.")]
        public float auditDuration = 1.5f;

        public int UsesRemaining { get; private set; }
        public int UsesPerRoom => usesPerRoom;

        /// <summary>(remaining, total)</summary>
        public event Action<int, int> OnUsesChanged;

        /// <summary>Fired the moment an audit begins for a clue.</summary>
        public event Action<ClueData> OnAuditStarted;

        /// <summary>Fired when the audit result is ready: (clue, isPlantedResult).</summary>
        public event Action<ClueData, bool> OnAuditCompleted;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            ResetForNewRoom();
        }

        /// <summary>Call this when the player enters a new room.</summary>
        public void ResetForNewRoom()
        {
            UsesRemaining = usesPerRoom;
            OnUsesChanged?.Invoke(UsesRemaining, usesPerRoom);
        }

        public bool CanAudit() => UsesRemaining > 0;

        public void RunAudit(ClueData clue)
        {
            if (!CanAudit() || clue == null) return;

            UsesRemaining--;
            OnUsesChanged?.Invoke(UsesRemaining, usesPerRoom);
            OnAuditStarted?.Invoke(clue);

            StartCoroutine(CompleteAuditAfterDelay(clue, auditDuration));
        }

        private IEnumerator CompleteAuditAfterDelay(ClueData clue, float delay)
        {
            yield return new WaitForSeconds(delay);
            OnAuditCompleted?.Invoke(clue, clue.isPlanted);
        }
    }
}
