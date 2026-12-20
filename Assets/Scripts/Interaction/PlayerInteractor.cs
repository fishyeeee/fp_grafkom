using UnityEngine;

namespace Apothecary
{
    /// <summary>
    /// Raycast dari kamera ke objek IInteractable, menampilkan petunjuk, dan memicu interaksi dengan tombol E.
    /// Juga menyimpan satu bahan yang sedang dibawa (untuk interaksi meracik ramuan).
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        public Camera viewCamera;
        public FirstPersonController controller;
        public float interactDistance = 2.6f;
        public LayerMask interactMask = ~0;

        public string HeldName { get; private set; }
        public Color HeldColor { get; private set; }
        public bool HasHeld { get; private set; }

        void Update()
        {
            if (viewCamera == null) return;

            if (controller != null && !controller.InputEnabled)
            {
                InteractionUI.SetPrompt(null);
                return;
            }

            IInteractable target = null;
            Transform t = viewCamera.transform;
            if (Physics.Raycast(t.position, t.forward, out RaycastHit hit, interactDistance,
                    interactMask, QueryTriggerInteraction.Collide))
            {
                target = hit.collider.GetComponentInParent<IInteractable>();
            }

            InteractionUI.SetPrompt(target != null ? target.GetPrompt(this) : null);

            if (target != null && GameInput.Down(GameKey.Interact))
                target.Interact(this);
        }

        public void Hold(string ingredientName, Color color)
        {
            HasHeld = true;
            HeldName = ingredientName;
            HeldColor = color;
            InteractionUI.SetHeld("Membawa: " + ingredientName);
        }

        public void ClearHeld()
        {
            HasHeld = false;
            HeldName = null;
            InteractionUI.SetHeld(null);
        }
    }
}
