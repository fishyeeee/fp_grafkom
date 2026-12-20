using System.Collections;
using UnityEngine;

namespace Apothecary
{
    /// <summary>
    /// Pindah ke sudut kamera sinematik dengan tombol 1, 2, 3 dan kembali ke player dengan 0.
    /// Berguna untuk screenshot, video demo, dan titik ukur benchmark yang konsisten.
    /// Cukup buat 1 sampai 3 objek kosong sebagai titik kamera lalu isi array presets.
    /// </summary>
    public class CameraShowcase : MonoBehaviour
    {
        public static CameraShowcase Instance { get; private set; }

        public Camera playerCamera;
        public FirstPersonController controller;
        public Transform[] presets;
        public float moveSeconds = 1.0f;

        Transform origParent;
        Vector3 origLocalPos;
        Quaternion origLocalRot;
        bool inShowcase;
        Coroutine routine;

        void Awake() { Instance = this; }
        void OnDestroy() { if (Instance == this) Instance = null; }

        void Update()
        {
            if (GameInput.Down(GameKey.Cam1)) ShowPreset(0);
            if (GameInput.Down(GameKey.Cam2)) ShowPreset(1);
            if (GameInput.Down(GameKey.Cam3)) ShowPreset(2);
            if (GameInput.Down(GameKey.CamPlayer)) ReturnToPlayer();
        }

        public void ShowPreset(int index, bool instant = false)
        {
            if (playerCamera == null || presets == null || index < 0 || index >= presets.Length || presets[index] == null) return;

            Transform cam = playerCamera.transform;
            if (!inShowcase)
            {
                origParent = cam.parent;
                origLocalPos = cam.localPosition;
                origLocalRot = cam.localRotation;
                inShowcase = true;
                if (controller != null) controller.InputEnabled = false;
            }

            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(MoveTo(presets[index], instant ? 0f : moveSeconds, false));
        }

        public void ReturnToPlayer()
        {
            if (!inShowcase || playerCamera == null) return;
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(MoveTo(origParent, moveSeconds, true));
        }

        IEnumerator MoveTo(Transform dest, float seconds, bool restore)
        {
            Transform cam = playerCamera.transform;
            cam.SetParent(null, true);

            Vector3 p0 = cam.position;
            Quaternion r0 = cam.rotation;
            Vector3 p1 = restore ? dest.TransformPoint(origLocalPos) : dest.position;
            Quaternion r1 = restore ? dest.rotation * origLocalRot : dest.rotation;

            float t = 0f;
            while (t < seconds)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / seconds));
                cam.position = Vector3.Lerp(p0, p1, k);
                cam.rotation = Quaternion.Slerp(r0, r1, k);
                yield return null;
            }

            cam.SetParent(dest, false);
            if (restore)
            {
                cam.localPosition = origLocalPos;
                cam.localRotation = origLocalRot;
                inShowcase = false;
                if (controller != null) controller.InputEnabled = true;
            }
            else
            {
                cam.localPosition = Vector3.zero;
                cam.localRotation = Quaternion.identity;
            }
            routine = null;
        }
    }
}
