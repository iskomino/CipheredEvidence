using UnityEngine;

namespace CipheredEvidence.Investigation
{
    /// <summary>
    /// Data definition for a single piece of evidence ("EVIDENCE: OIL CONTRACT" panel).
    /// Create instances via: Assets > Create > Ciphered Evidence > Clue Data
    /// </summary>
    [CreateAssetMenu(fileName = "NewClue", menuName = "Ciphered Evidence/Clue Data")]
    public class ClueData : ScriptableObject
    {
        [Header("Identity")]
        public string clueId;
        public string title;

        [Header("Description")]
        [TextArea(2, 5)]
        public string description;

        [Header("Observations (shown as bullet list)")]
        public string[] observations;

        [Header("Ground Truth — 70/30 Deception Matrix")]
        [Tooltip("If TRUE, this clue is PLANTED (the 30%% misleading evidence). " +
                 "If FALSE, it's part of the 70%% real evidence.")]
        public bool isPlanted;

        [Header("AI Audit Result Text")]
        public string realResultText = "LIKELY AUTHENTIC";
        public string plantedResultText = "LIKELY PLANTED";

        [Header("Visuals")]
        public Sprite icon;

        [Header("AI Analysis Text (уникальный для каждой улики)")]
        [TextArea(2, 4)]
        public string aiAnalysisText = "Analyzing evidence...";

        [Tooltip("Сколько секунд AI 'думает' перед ответом")]
        public float aiThinkingTime = 2.5f;
    }
}
