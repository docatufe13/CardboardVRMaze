using UnityEngine;

namespace Ftn.MinotaurMaze
{
    public sealed class GazeTarget : MonoBehaviour
    {
        [SerializeField] GazeController controller;
        [SerializeField] MonoBehaviour receiver;

        public bool Available => receiver != null && receiver.isActiveAndEnabled
            && receiver is IInteractable action && action.Available;
        public void OnPointerEnter()
        {
            if (isActiveAndEnabled && (gameObject.layer == 6 || gameObject.layer == 3) && controller != null)
                controller.BeginFocus(this);
        }

        public void OnPointerExit()
        {
            if (controller != null) controller.EndFocus(this);
        }

        void OnDisable() => OnPointerExit();

        public void Activate()
        {
            if (Available) ((IInteractable)receiver).Interact();
        }
    }
}
