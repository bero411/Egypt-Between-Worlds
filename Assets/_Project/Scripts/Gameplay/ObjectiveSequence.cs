using System;
using UnityEngine;

namespace EgyptBetweenWorlds.Gameplay
{
    /// <summary>
    /// Small event-driven objective sequence for future missions and activities.
    /// Objectives are authored in the Inspector and advanced through CompleteCurrentObjective.
    /// </summary>
    public sealed class ObjectiveSequence : MonoBehaviour
    {
        [Serializable]
        public sealed class Objective
        {
            [TextArea(1, 3)] public string description;
        }

        [SerializeField] private Objective[] objectives;
        [SerializeField] private bool startOnAwake = true;

        public int CurrentIndex { get; private set; } = -1;
        public bool IsRunning { get; private set; }
        public bool IsComplete { get; private set; }
        public string CurrentDescription =>
            IsRunning && objectives != null && CurrentIndex >= 0 && CurrentIndex < objectives.Length
                ? objectives[CurrentIndex].description
                : string.Empty;

        public event Action<int, string> ObjectiveChanged;
        public event Action SequenceCompleted;

        private void Awake()
        {
            if (startOnAwake)
                Begin();
        }

        public void Begin()
        {
            if (objectives == null || objectives.Length == 0)
            {
                Debug.LogWarning("ObjectiveSequence has no objectives.", this);
                return;
            }

            CurrentIndex = 0;
            IsRunning = true;
            IsComplete = false;
            ObjectiveChanged?.Invoke(CurrentIndex, CurrentDescription);
        }

        public void CompleteCurrentObjective()
        {
            if (!IsRunning || IsComplete)
                return;

            CurrentIndex++;
            if (CurrentIndex >= objectives.Length)
            {
                IsRunning = false;
                IsComplete = true;
                SequenceCompleted?.Invoke();
                return;
            }

            ObjectiveChanged?.Invoke(CurrentIndex, CurrentDescription);
        }

        public void ResetSequence()
        {
            CurrentIndex = -1;
            IsRunning = false;
            IsComplete = false;
        }
    }
}
