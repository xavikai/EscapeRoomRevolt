using System.Collections;
using UnityEngine;

namespace EscapeRoomRevolt.Systems.Feedback
{
    public enum ButtonPressMode { Momentary, StayPressed, ReleaseOnWrongSequence }

    public class ButtonFeedback : MonoBehaviour
    {
        [SerializeField] private ButtonPressMode _pressMode;
        [Tooltip("The visual object to push inward.")]
        [SerializeField] private Transform _visualTransform;
        [Tooltip("Direction of the press in the Visual Transform parent's local axes.")]
        [SerializeField] private Vector3 _pushDirection = Vector3.forward;
        [Tooltip("How far inward it goes when pushed.")]
        [SerializeField] private float _pushDistance = 0.05f;
        [Tooltip("Duration of the push animation.")]
        [SerializeField] private float _pushDuration = 0.1f;
        [Tooltip("Audio to play when pushed.")]
        [SerializeField] private AudioSource _audioSource;
        [Tooltip("Optional material emission controlled by the same press and release as the button.")]
        [SerializeField] private EmissiveToggle _pressedEmission;

        private Vector3 _originalPosition;
        private Coroutine _pushCoroutine;
        private bool _restCaptured;
        private bool _releaseRequested = true;

        public ButtonPressMode PressMode => _pressMode;
        public AudioSource AudioSource => _audioSource;

        private void CaptureRestPosition()
        {
            if (_restCaptured || _visualTransform == null) return;
            _originalPosition = _visualTransform.localPosition;
            _restCaptured = true;
        }

        public void PlayFeedback()
        {
            CaptureRestPosition();
            if (_audioSource != null && _audioSource.resource != null) _audioSource.Play();
            StopMotion();
            _releaseRequested = _pressMode == ButtonPressMode.Momentary;
            if (_pushDuration <= 0f || !isActiveAndEnabled)
            {
                SetPressedInstantly(!_releaseRequested);
                return;
            }

            if (_pressedEmission != null) _pressedEmission.SetLit(true, instant: true);
            _pushCoroutine = StartCoroutine(PressRoutine());
        }

        public void ReleaseFeedback()
        {
            if (_releaseRequested) return;
            _releaseRequested = true;
            // If the final input just failed, let that button finish moving in before it releases.
            if (_pushCoroutine != null) return;
            if (_pushDuration <= 0f || !isActiveAndEnabled)
            {
                SetPressedInstantly(false);
                return;
            }
            _pushCoroutine = StartCoroutine(ReleaseRoutine());
        }

        public void SetPressedInstantly(bool pressed)
        {
            CaptureRestPosition();
            StopMotion();
            _releaseRequested = !pressed;
            if (_visualTransform != null)
                _visualTransform.localPosition = pressed ? PressedPosition : _originalPosition;
            if (_pressedEmission != null) _pressedEmission.SetLit(pressed, instant: true);
        }

        private void OnDisable()
        {
            if (_pushCoroutine != null) SetPressedInstantly(!_releaseRequested);
        }

        private Vector3 PressedPosition => _originalPosition + _pushDirection.normalized * _pushDistance;

        private void StopMotion()
        {
            if (_pushCoroutine == null) return;
            StopCoroutine(_pushCoroutine);
            _pushCoroutine = null;
        }

        private IEnumerator PressRoutine()
        {
            yield return MoveTo(PressedPosition);
            if (_releaseRequested) yield return ReleaseRoutine();
            _pushCoroutine = null;
        }

        private IEnumerator ReleaseRoutine()
        {
            if (_pressedEmission != null) _pressedEmission.SetLit(false, instant: true);
            yield return MoveTo(_originalPosition);
            _pushCoroutine = null;
        }

        private IEnumerator MoveTo(Vector3 target)
        {
            float duration = _pushDuration * .5f;
            Vector3 start = _visualTransform != null ? _visualTransform.localPosition : target;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                if (_visualTransform != null)
                    _visualTransform.localPosition = Vector3.Lerp(start, target, elapsed / duration);
                yield return null;
            }
        }
    }
}
