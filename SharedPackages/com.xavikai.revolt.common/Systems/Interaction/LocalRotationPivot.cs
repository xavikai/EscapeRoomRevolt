using UnityEngine;

namespace EscapeRoomRevolt.Systems.Interaction
{
    /// <summary>Preserves the authored offset to a hinge while changing local rotation.</summary>
    internal readonly struct LocalRotationPivot
    {
        private readonly bool _hasPivot;
        private readonly Vector3 _hinge;
        private readonly Vector3 _offset;

        public LocalRotationPivot(Transform visual, Transform pivot)
        {
            _hasPivot = pivot != null;
            _hinge = !_hasPivot ? Vector3.zero : visual.parent != null
                ? visual.parent.InverseTransformPoint(pivot.position)
                : pivot.position;
            _offset = Quaternion.Inverse(visual.localRotation) * (visual.localPosition - _hinge);
        }

        public void Apply(Transform visual, Quaternion rotation)
        {
            if (_hasPivot) visual.localPosition = _hinge + rotation * _offset;
            visual.localRotation = rotation;
        }
    }
}
