using System;
using UnityEngine;

namespace CipheredEvidence.Core
{
    public class TimerSystem : MonoBehaviour
    {
        public static TimerSystem Instance { get; private set; }

        [Header("Settings")]
        public float startingTimeSeconds = 22f * 60f + 47f;

        [Header("Penalties (in seconds)")]
        public float falseAccusationPenalty = 15f * 60f;
        public float wrongPasswordPenalty = 30f;

        [Header("Звук")]
        public AudioClip penaltySound;

        public float TimeRemaining { get; private set; }
        public bool IsRunning { get; private set; }

        public event Action<float> OnTimeChanged;
        public event Action OnTimeUp;
        public event Action<float, string> OnPenaltyApplied;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        void Start()
        {
            TimeRemaining = startingTimeSeconds;
            IsRunning = true;
            OnTimeChanged?.Invoke(TimeRemaining);
        }

        void Update()
        {
            if (!IsRunning) return;

            TimeRemaining -= Time.deltaTime;
            if (TimeRemaining <= 0f)
            {
                TimeRemaining = 0f;
                IsRunning = false;
                OnTimeChanged?.Invoke(TimeRemaining);
                OnTimeUp?.Invoke();
                return;
            }

            OnTimeChanged?.Invoke(TimeRemaining);
        }

        public void ApplyPenalty(float seconds, string reason)
        {
            TimeRemaining = Mathf.Max(0f, TimeRemaining - seconds);
            OnPenaltyApplied?.Invoke(seconds, reason);
            OnTimeChanged?.Invoke(TimeRemaining);

            if (penaltySound != null && Camera.main != null)
                AudioSource.PlayClipAtPoint(penaltySound, Camera.main.transform.position);

            if (TimeRemaining <= 0f && IsRunning)
            {
                IsRunning = false;
                OnTimeUp?.Invoke();
            }
        }

        public void Pause() => IsRunning = false;
        public void Resume() => IsRunning = true;

        public static string Format(float seconds)
        {
            seconds = Mathf.Max(0f, seconds);
            int minutes = Mathf.FloorToInt(seconds / 60f);
            int secs = Mathf.FloorToInt(seconds % 60f);
            return $"{minutes:00}:{secs:00}";
        }
    }
}