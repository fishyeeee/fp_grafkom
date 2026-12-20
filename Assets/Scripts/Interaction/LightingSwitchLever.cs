using UnityEngine;

namespace Apothecary
{
    /// <summary>
    /// Interaksi 1: tuas/lonceng untuk mengganti suasana toko antara siang dan malam magis.
    /// </summary>
    public class LightingSwitchLever : MonoBehaviour, IInteractable
    {
        [Tooltip("Bagian tuas yang diputar. Boleh dikosongkan.")]
        public Transform lever;
        public Vector3 dayEuler = new Vector3(-35f, 0f, 0f);
        public Vector3 nightEuler = new Vector3(35f, 0f, 0f);
        public float rotateSpeed = 6f;

        void Update()
        {
            if (lever == null || LightingModeManager.Instance == null) return;
            Quaternion goal = Quaternion.Euler(LightingModeManager.Instance.IsNight ? nightEuler : dayEuler);
            lever.localRotation = Quaternion.Slerp(lever.localRotation, goal, 1f - Mathf.Exp(-rotateSpeed * Time.deltaTime));
        }

        public string GetPrompt(PlayerInteractor who)
        {
            var m = LightingModeManager.Instance;
            if (m == null) return null;
            return m.IsNight ? "[E] Kembalikan suasana siang" : "[E] Bangkitkan toko sihir (malam)";
        }

        public void Interact(PlayerInteractor who)
        {
            var m = LightingModeManager.Instance;
            if (m == null) return;
            m.Toggle();
            InteractionUI.Toast(m.IsNight ? "Malam tiba, toko menjadi hidup..." : "Matahari kembali bersinar.");
        }
    }
}
