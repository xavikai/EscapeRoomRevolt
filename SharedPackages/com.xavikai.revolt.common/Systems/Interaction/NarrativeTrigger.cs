using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EscapeRoomRevolt.Core;
using EscapeRoomRevolt.Core.Save;
using EscapeRoomRevolt.Systems.Inventory;

namespace EscapeRoomRevolt.Systems.Interaction
{
    public enum NarrativePlayMode
    {
        Once,
        Always,
        ProgressiveHints
    }

    [Serializable]
    public struct SubtitleLine
    {
        [TextArea(2, 4)]
        public string text;
        public float duration;
    }

    [Serializable]
    public class NarrativeSequence
    {
        [Tooltip("Optional audio clip to play with these subtitles")]
        public AudioClip audioClip;
        public List<SubtitleLine> subtitleLines = new List<SubtitleLine>();
    }

    [RequireComponent(typeof(BoxCollider))]
    [RequireComponent(typeof(AudioSource))]
    [RequireComponent(typeof(Rigidbody))]
    public class NarrativeTrigger : MonoBehaviour, ISaveable
    {
        [Header("Save System")]
        [SerializeField] private string _guid = System.Guid.NewGuid().ToString();

        [Header("Trigger Settings")]
        [SerializeField] private NarrativePlayMode _playMode = NarrativePlayMode.Once;
        [Tooltip("Seconds to wait before this trigger can be activated again (for Always and ProgressiveHints modes)")]
        [SerializeField] private float _cooldownTime = 5f;

        [Header("Stop Condition")]
        [Tooltip("Optional. Once this item has entered the inventory, this trigger no longer starts a new playback, even after the item is used.")]
        [SerializeField] private InventoryItemData _stopAfterItemAcquired;

        [Header("Narrative Content")]
        [Tooltip("For ProgressiveHints, the first element plays first. Next time triggered, the second plays, etc.")]
        [SerializeField] private List<NarrativeSequence> _sequences = new List<NarrativeSequence>();

        private AudioSource _audioSource;
        private Coroutine _subtitleCoroutine;
        
        // State variables
        private bool _hasPlayedOnce = false;
        private bool _stopped;
        private int _currentSequenceIndex = 0;
        private float _lastPlayTime = -9999f;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            GetComponent<BoxCollider>().isTrigger = true;
            var body = GetComponent<Rigidbody>();
            if (body == null) body = gameObject.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }

        private void Start()
        {
            SaveManager.Instance?.Register(this);
        }

        private void OnDestroy()
        {
            SaveManager.Instance?.Unregister(this);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (PlayerTriggerUtility.IsPlayer(other))
            {
                TryPlay();
            }
        }

        private void TryPlay()
        {
            if (!isActiveAndEnabled || _stopped || _sequences.Count == 0) return;
            if (_stopAfterItemAcquired != null &&
                InventoryManager.Instance != null && InventoryManager.Instance.HasAcquiredItem(_stopAfterItemAcquired.ItemId)) return;
            
            if (_playMode == NarrativePlayMode.Once && _hasPlayedOnce)
                return;

            if (Time.time < _lastPlayTime + _cooldownTime)
                return;

            PlaySequence();
        }

        /// <summary>Prevents future playback. Can be wired to a UnityEvent such as a puzzle's On Solved.</summary>
        public void StopRepeating() => _stopped = true;

        private void PlaySequence()
        {
            _hasPlayedOnce = true;
            _lastPlayTime = Time.time;

            NarrativeSequence seq = _sequences[_currentSequenceIndex];

            // Handle Audio
            if (seq.audioClip != null)
            {
                _audioSource.clip = seq.audioClip;
                _audioSource.Play();
            }

            // Handle Subtitles
            if (_subtitleCoroutine != null)
            {
                StopCoroutine(_subtitleCoroutine);
            }
            if (seq.subtitleLines.Count > 0)
            {
                _subtitleCoroutine = StartCoroutine(ShowSubtitlesRoutine(seq.subtitleLines));
            }

            // Advance index for ProgressiveHints
            if (_playMode == NarrativePlayMode.ProgressiveHints)
            {
                _currentSequenceIndex = Mathf.Min(_currentSequenceIndex + 1, _sequences.Count - 1);
            }
        }

        private IEnumerator ShowSubtitlesRoutine(List<SubtitleLine> lines)
        {
            foreach (var line in lines)
            {
                EventBus.Publish(new RequestShowSubtitle { text = line.text });
                yield return new WaitForSeconds(line.duration);
            }

            EventBus.Publish(new RequestHideSubtitle());
        }

        public string SaveId => _guid;

        public string SaveData()
        {
            var myState = new NarrativeState
            {
                hasPlayedOnce = _hasPlayedOnce,
                stopped = _stopped,
                currentSequenceIndex = _currentSequenceIndex
            };
            return JsonUtility.ToJson(myState);
        }

        public void LoadData(string json)
        {
            if (!string.IsNullOrEmpty(json))
            {
                var myState = JsonUtility.FromJson<NarrativeState>(json);
                if (myState == null) return;
                _hasPlayedOnce = myState.hasPlayedOnce;
                _stopped = myState.stopped;
                _currentSequenceIndex = Mathf.Clamp(myState.currentSequenceIndex, 0, Mathf.Max(0, _sequences.Count - 1));
            }
        }

        [Serializable]
        private class NarrativeState
        {
            public bool hasPlayedOnce;
            public bool stopped;
            public int currentSequenceIndex;
        }

        private void OnDrawGizmos()
        {
            BoxCollider col = GetComponent<BoxCollider>();
            if (col != null)
            {
                Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
                Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, transform.lossyScale);
                Gizmos.DrawCube(col.center, col.size);
                Gizmos.color = new Color(0f, 1f, 0f, 1f);
                Gizmos.DrawWireCube(col.center, col.size);
            }
        }
    }
}
