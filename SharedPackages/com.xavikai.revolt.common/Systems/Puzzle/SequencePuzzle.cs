using System;
using System.Collections.Generic;
using UnityEngine;

namespace EscapeRoomRevolt.Systems.Puzzle
{
    /// <summary>
    /// A puzzle that requires interacting with objects in a specific order.
    /// E.g. pulling levers, pressing colored buttons, or stepping on plates.
    /// </summary>
    public class SequencePuzzle : PuzzleController
    {
        public enum SequenceValidation { EachStep, FullSequence }

        [Header("Sequence Settings")]
        [Tooltip("The correct sequence of IDs that the player must input")]
        [SerializeField] private List<string> _correctSequence = new List<string>();
        [Tooltip("Shuffles the order of the steps above each playthrough (same steps, seeded from SaveManager.RunSeed), instead of always requiring the authored order.")]
        [SerializeField] private bool _randomizeOrder;
        [Tooltip("Check each input immediately, or wait until the entire combination has been entered.")]
        [SerializeField] private SequenceValidation _validation;

        private readonly List<string> _currentSequence = new List<string>();
        private readonly List<string> _pressedSteps = new List<string>();
        internal IReadOnlyList<string> CorrectSequence => _correctSequence;

        internal event Action<string> StepEntered;
        internal event Action AttemptFailed;
        internal event Action FeedbackRestored;

        internal bool IsHeldInAttempt(string stepId) =>
            (IsSolved ? _correctSequence : _currentSequence)?.Contains(stepId) == true;

        internal bool IsLatched(string stepId) => _pressedSteps.Contains(stepId) || IsHeldInAttempt(stepId);

        protected override void Awake()
        {
            base.Awake();
            if (_randomizeOrder && _correctSequence != null) ShuffleSequence(new System.Random(ResolveVariantSeed()));
        }

        private void ShuffleSequence(System.Random random)
        {
            for (int i = _correctSequence.Count - 1; i > 0; i--)
            {
                int swapIndex = random.Next(i + 1);
                (_correctSequence[i], _correctSequence[swapIndex]) = (_correctSequence[swapIndex], _correctSequence[i]);
            }
        }

        /// <summary>Registers an input step into the current sequence.</summary>
        public void InputStep(string stepId)
        {
            if (IsSolved) return;
            if (_correctSequence == null || _correctSequence.Count == 0) return;

            SetInProgress();
            _currentSequence.Add(stepId);
            if (!_pressedSteps.Contains(stepId)) _pressedSteps.Add(stepId);
            StepEntered?.Invoke(stepId);

            bool complete = _currentSequence.Count == _correctSequence.Count;
            if (_validation == SequenceValidation.FullSequence && !complete) return;
            if (!MatchesCorrectPrefix(_currentSequence))
            {
                _currentSequence.Clear();
                AttemptFailed?.Invoke();
                Fail("Wrong sequence step");
                return;
            }

            if (complete) Solve();
        }

        private bool MatchesCorrectPrefix(List<string> steps)
        {
            for (int i = 0; i < steps.Count; i++)
                if (steps[i] != _correctSequence[i]) return false;
            return true;
        }

        protected override void OnPuzzleReset()
        {
            _currentSequence.Clear();
            _pressedSteps.Clear();
            FeedbackRestored?.Invoke();
        }

        [System.Serializable]
        private sealed class SequenceSaveData
        {
            public int stateIndex;
            public List<string> chosenOrder;
            public List<string> currentSequence;
            public List<string> pressedSteps;
        }

        public override string SaveData()
        {
            return JsonUtility.ToJson(new SequenceSaveData
            {
                stateIndex = (int)State,
                chosenOrder = _correctSequence,
                currentSequence = _currentSequence,
                pressedSteps = _pressedSteps
            });
        }

        public override void LoadData(string json)
        {
            SequenceSaveData data = JsonUtility.FromJson<SequenceSaveData>(json);
            if (data == null) return;
            if (data.chosenOrder != null && data.chosenOrder.Count > 0) _correctSequence = data.chosenOrder;
            _currentSequence.Clear();
            if (data.currentSequence != null && _correctSequence != null &&
                data.currentSequence.Count < _correctSequence.Count &&
                (_validation == SequenceValidation.FullSequence || MatchesCorrectPrefix(data.currentSequence)))
                _currentSequence.AddRange(data.currentSequence);

            _pressedSteps.Clear();
            _pressedSteps.AddRange(data.pressedSteps ?? _currentSequence);
            base.LoadData(json);
            FeedbackRestored?.Invoke();
        }
    }
}
