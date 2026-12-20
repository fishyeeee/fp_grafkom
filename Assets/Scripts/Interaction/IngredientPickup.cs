using System.Collections;
using UnityEngine;

namespace Apothecary
{
    /// <summary>
    /// Bagian dari interaksi 3 (meracik ramuan): mengambil bahan dari rak.
    /// Bahan muncul kembali setelah beberapa detik sehingga player bisa meracik berulang.
    /// </summary>
    public class IngredientPickup : MonoBehaviour, IInteractable
    {
        public string ingredientName = "Akar Mandrake";
        public Color ingredientColor = new Color(0.3f, 0.9f, 0.4f);
        public float respawnSeconds = 6f;

        Renderer[] renderers;
        Collider[] colliders;

        void Awake()
        {
            renderers = GetComponentsInChildren<Renderer>(true);
            colliders = GetComponentsInChildren<Collider>(true);
        }

        public string GetPrompt(PlayerInteractor who)
        {
            if (who.HasHeld) return "[E] Tukar dengan " + ingredientName;
            return "[E] Ambil " + ingredientName;
        }

        public void Interact(PlayerInteractor who)
        {
            who.Hold(ingredientName, ingredientColor);
            InteractionUI.Toast("Mengambil " + ingredientName);
            StartCoroutine(Respawn());
        }

        IEnumerator Respawn()
        {
            SetVisible(false);
            yield return new WaitForSeconds(respawnSeconds);
            SetVisible(true);
        }

        void SetVisible(bool v)
        {
            foreach (var r in renderers) r.enabled = v;
            foreach (var c in colliders) c.enabled = v;
        }
    }
}
