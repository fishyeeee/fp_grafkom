using UnityEngine;

namespace Apothecary
{
    /// <summary>
    /// Kontrol first-person: WASD + mouse + Shift untuk lari. Memakai CharacterController
    /// sehingga player tidak menembus lantai dan dinding yang punya collider.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [DisallowMultipleComponent]
    public class FirstPersonController : MonoBehaviour
    {
        [Header("Referensi")]
        public Transform cameraPivot;

        [Header("Gerak")]
        public float walkSpeed = 3.2f;
        public float sprintSpeed = 5.2f;
        public float acceleration = 12f;
        public float gravity = -18f;

        [Header("Kamera")]
        public float mouseSensitivity = 2f;
        public float maxLookAngle = 80f;

        public bool InputEnabled { get; set; } = true;

        CharacterController cc;
        float pitch;
        float verticalVelocity;
        Vector3 planarVelocity;

        void Awake()
        {
            cc = GetComponent<CharacterController>();
        }

        void Start()
        {
            SetCursorLocked(true);
        }

        void Update()
        {
            if (GameInput.Down(GameKey.Escape))
                SetCursorLocked(Cursor.lockState != CursorLockMode.Locked);
            else if (Cursor.lockState != CursorLockMode.Locked && GameInput.ClickDown())
                SetCursorLocked(true);

            bool active = InputEnabled && Cursor.lockState == CursorLockMode.Locked;

            if (active) Look();
            Move(active);
        }

        void Look()
        {
            Vector2 look = GameInput.Look() * mouseSensitivity;
            transform.Rotate(0f, look.x, 0f);
            pitch = Mathf.Clamp(pitch - look.y, -maxLookAngle, maxLookAngle);
            if (cameraPivot != null)
                cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        void Move(bool active)
        {
            Vector2 input = active ? GameInput.Move() : Vector2.zero;
            float speed = GameInput.Held(GameKey.Sprint) ? sprintSpeed : walkSpeed;
            Vector3 wish = (transform.right * input.x + transform.forward * input.y) * speed;
            planarVelocity = Vector3.Lerp(planarVelocity, wish, 1f - Mathf.Exp(-acceleration * Time.deltaTime));

            if (cc.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = planarVelocity + Vector3.up * verticalVelocity;
            cc.Move(velocity * Time.deltaTime);
        }

        public static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
