using UnityEditor;
using UnityEngine;

namespace EscapeRoomRevolt.EditorTools
{
    public sealed class OpenableWizard : ScriptableWizard
    {
        public enum OpenableShape { Door, Cabinet, Drawer }

        [Tooltip("Sets the placeholder size and initial movement.")]
        public OpenableShape shape;

        private void OnWizardCreate() => InteractableCreator.CreateOpenable(shape);
    }
}
