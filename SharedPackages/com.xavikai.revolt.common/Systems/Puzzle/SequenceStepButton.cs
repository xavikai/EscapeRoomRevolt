using EscapeRoomRevolt.Systems.Feedback;
using UnityEngine;

namespace EscapeRoomRevolt.Systems.Puzzle
{
    /// <summary>Lets a plain UnityEvent (e.g. InteractableTrigger.OnInteractEvent) feed a step into SequencePuzzle from the Inspector, without the designer having to pass the id in code.</summary>
    public sealed class SequenceStepButton : MonoBehaviour
    {
        [SerializeField] private SequencePuzzle _puzzle;
        [SerializeField] private string _stepId;
        [Tooltip("Optional press animation or emission. Defaults to the Button Feedback on this object.")]
        [SerializeField] private ButtonFeedback _feedback;

        internal string StepId => _stepId;
        internal SequencePuzzle Puzzle => _puzzle;
        internal AudioSource NoteSource
        {
            get
            {
                ButtonFeedback feedback = _feedback != null ? _feedback : GetComponent<ButtonFeedback>();
                return feedback != null && feedback.AudioSource != null
                    ? feedback.AudioSource
                    : GetComponent<AudioSource>();
            }
        }

        private void OnEnable()
        {
            if (_feedback == null) _feedback = GetComponent<ButtonFeedback>();
            if (_puzzle == null || _feedback == null) return;
            _puzzle.StepEntered += OnStepEntered;
            _puzzle.AttemptFailed += OnAttemptFailed;
            _puzzle.FeedbackRestored += SyncFeedback;
            SyncFeedback();
        }

        private void OnDisable()
        {
            if (_puzzle == null) return;
            _puzzle.StepEntered -= OnStepEntered;
            _puzzle.AttemptFailed -= OnAttemptFailed;
            _puzzle.FeedbackRestored -= SyncFeedback;
        }

        public void Press()
        {
            if (_puzzle != null) _puzzle.InputStep(_stepId);
        }

        private void OnStepEntered(string stepId)
        {
            if (_feedback != null && stepId == _stepId) _feedback.PlayFeedback();
        }

        private void OnAttemptFailed()
        {
            if (_feedback != null && _feedback.PressMode == ButtonPressMode.ReleaseOnWrongSequence)
                _feedback.ReleaseFeedback();
        }

        private void SyncFeedback()
        {
            if (_feedback == null) return;
            bool pressed = _feedback.PressMode switch
            {
                ButtonPressMode.StayPressed => _puzzle.IsLatched(_stepId),
                ButtonPressMode.ReleaseOnWrongSequence => _puzzle.IsHeldInAttempt(_stepId),
                _ => false
            };
            _feedback.SetPressedInstantly(pressed);
        }
    }
}
