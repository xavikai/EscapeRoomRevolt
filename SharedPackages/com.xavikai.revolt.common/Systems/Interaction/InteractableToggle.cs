using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using EscapeRoomRevolt.Core;

namespace EscapeRoomRevolt.Systems.Interaction
{
    public enum ToggleMovementType
    {
        Rotate,
        Slide
    }

    /// <summary>
    /// An interactable object with two states (On/Off).
    /// Can visually rotate (like a lever) or slide (like a switch).
    /// </summary>
    public class InteractableToggle : InteractableBase
    {
        [Header("Toggle Settings")]
        [SerializeField] private bool _isOn = false;
        [SerializeField] private string _promptOn = "Apagar";
        [SerializeField] private string _promptOff = "Encender";

        [Header("Movement Settings")]
        [SerializeField] private ToggleMovementType _movementType = ToggleMovementType.Rotate;
        [SerializeField] private float _transitionDuration = 0.2f;
        [SerializeField] private Transform _visualTransform;

        [Header("Rotate Settings")]
        [Tooltip("The object whose position defines the hinge. If null, the visualTransform's own center is used.")]
        [SerializeField] private Transform _customPivot;
        [SerializeField] private Vector3 _offAngles = Vector3.zero;
        [SerializeField] private Vector3 _onAngles = new Vector3(45f, 0f, 0f);

        [Header("Slide Settings")]
        [SerializeField] private Vector3 _offPosition = Vector3.zero;
        [SerializeField] private Vector3 _onPosition = new Vector3(0f, -0.1f, 0f);

        [Header("Audio")]
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _toggleSound;

        [Header("Events")]
        public UnityEvent<bool> OnStateToggled;
        [Tooltip("When a saved game is loaded, invoke On State Toggled with the restored state so lights or other listeners that have no save of their own match the lever. Leave off when a listener is a puzzle input, which restores itself.")]
        [SerializeField] private bool _invokeEventOnLoad;
        
        public bool IsOn => _isOn;
        
        public override string InteractionPrompt => _isOn ? _promptOn : _promptOff;

        private Coroutine _transitionCoroutine;
        private LocalRotationPivot _rotationPivot;
        private bool _restPoseCaptured;

        protected override void Start()
        {
            base.Start();
            ApplyStateInstantly();
        }

        private void ResolveVisualTransform()
        {
            if (_restPoseCaptured) return;
            if (_visualTransform == null)
            {
                _visualTransform = transform.Find(gameObject.name.Replace("_Logic", "") + "_Visuals");
                if (_visualTransform == null) _visualTransform = transform;
            }

            _rotationPivot = new LocalRotationPivot(_visualTransform, _customPivot);
            _restPoseCaptured = true;
        }

        protected override void OnInteract()
        {
            ResolveVisualTransform();
            _isOn = !_isOn;
            
            if (_audioSource != null && _toggleSound != null)
            {
                _audioSource.PlayOneShot(_toggleSound);
            }

            if (_transitionCoroutine != null) StopCoroutine(_transitionCoroutine);
            _transitionCoroutine = StartCoroutine(TransitionRoutine());

            OnStateToggled?.Invoke(_isOn);
        }

        private void ApplyStateInstantly()
        {
            ResolveVisualTransform();
            if (_movementType == ToggleMovementType.Rotate)
                _rotationPivot.Apply(_visualTransform, Quaternion.Euler(_isOn ? _onAngles : _offAngles));
            else
            {
                _visualTransform.localPosition = _isOn ? _onPosition : _offPosition;
            }
        }

        [System.Serializable]
        private sealed class ToggleSaveData { public bool isOn; }

        public override string SaveData() => JsonUtility.ToJson(new ToggleSaveData { isOn = _isOn });

        public override void LoadData(string json)
        {
            ToggleSaveData data = JsonUtility.FromJson<ToggleSaveData>(json);
            if (data == null) return;
            _isOn = data.isOn;
            if (_transitionCoroutine != null)
            {
                StopCoroutine(_transitionCoroutine);
                _transitionCoroutine = null;
            }
            ApplyStateInstantly();
            if (_invokeEventOnLoad) OnStateToggled?.Invoke(_isOn);
        }

        private IEnumerator TransitionRoutine()
        {
            float elapsed = 0f;
            
            Quaternion startRot = _visualTransform.localRotation;
            Quaternion endRot = Quaternion.Euler(_isOn ? _onAngles : _offAngles);

            Vector3 startPos = _visualTransform.localPosition;
            Vector3 endPos = _isOn ? _onPosition : _offPosition;


            while (elapsed < _transitionDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / _transitionDuration;

                if (_movementType == ToggleMovementType.Rotate)
                {
                    _rotationPivot.Apply(_visualTransform, Quaternion.Slerp(startRot, endRot, t));
                }
                else
                {
                    _visualTransform.localPosition = Vector3.Lerp(startPos, endPos, t);
                }

                yield return null;
            }

            ApplyStateInstantly();
        }
    }
}
