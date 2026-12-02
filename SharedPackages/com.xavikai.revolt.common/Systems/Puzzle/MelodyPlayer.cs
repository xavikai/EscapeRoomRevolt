using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EscapeRoomRevolt.Systems.Puzzle
{
    /// <summary>
    /// Plays back the melody the player is meant to repeat, one note at a time.
    ///
    /// With a sequence assigned, the clue follows the actual solution including repeated steps and
    /// the order chosen or restored for this run.
    /// </summary>
    public sealed class MelodyPlayer : MonoBehaviour
    {
        [Tooltip("The Sequence Puzzle that supplies the playback order.")]
        [SerializeField] private SequencePuzzle _sequence;
        [Tooltip("Optional container for the sequence buttons. Defaults to the Sequence Puzzle object.")]
        [SerializeField] private Transform _buttonRoot;
        [Tooltip("Manual playback order for existing scenes with no Sequence assigned.")]
        [SerializeField] private List<AudioSource> _notes = new List<AudioSource>();
        [Tooltip("Seconds between notes.")]
        [SerializeField, Min(.1f)] private float _gap = .6f;
        [Tooltip("Ignore repeat presses while it is still playing, so the melody can't overlap itself.")]
        [SerializeField] private bool _ignoreWhilePlaying = true;

        public bool IsPlaying { get; private set; }

        /// <summary>Plays the melody. Safe to call from a UnityEvent.</summary>
        public void Play()
        {
            if (!isActiveAndEnabled || (_ignoreWhilePlaying && IsPlaying)) return;
            IReadOnlyList<AudioSource> notes = ResolveNotes();
            if (notes != null && notes.Count > 0) StartCoroutine(PlayRoutine(notes));
        }

        private IReadOnlyList<AudioSource> ResolveNotes()
        {
            if (_sequence == null) return _notes;
            var sources = new Dictionary<string, AudioSource>();
            Transform root = _buttonRoot != null ? _buttonRoot : _sequence.transform;
            foreach (SequenceStepButton button in root.GetComponentsInChildren<SequenceStepButton>(true))
            {
                if (button.Puzzle != _sequence || string.IsNullOrEmpty(button.StepId)) continue;
                AudioSource note = button.NoteSource;
                if (note != null && note.resource != null) sources.TryAdd(button.StepId, note);
            }

            var notes = new List<AudioSource>();
            if (_sequence.CorrectSequence == null) return notes;
            foreach (string step in _sequence.CorrectSequence)
            {
                if (step == null || !sources.TryGetValue(step, out AudioSource note))
                {
                    Debug.LogWarning($"[MelodyPlayer] Assign an audio clip to sequence step '{step}' before playing the clue.", this);
                    return null;
                }
                notes.Add(note);
            }
            return notes;
        }

        private int _playingCount;

        private void OnDisable()
        {
            StopAllCoroutines();
            _playingCount = 0;
            IsPlaying = false;
        }

        private IEnumerator PlayRoutine(IReadOnlyList<AudioSource> notes)
        {
            _playingCount++;
            IsPlaying = true;
            foreach (AudioSource note in notes)
            {
                if (note != null) note.Play();
                yield return new WaitForSeconds(_gap);
            }
            IsPlaying = --_playingCount > 0;
        }
    }
}
