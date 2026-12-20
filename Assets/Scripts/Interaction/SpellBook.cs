using UnityEngine;

namespace Apothecary
{
    /// <summary>
    /// Interaksi 5: membuka buku mantra dan menampilkan informasi objek.
    /// Panel menutup sendiri bila player menjauh.
    /// </summary>
    public class SpellBook : MonoBehaviour, IInteractable
    {
        public string title = "Buku Mantra Tua";
        [TextArea(4, 12)]
        public string body = "Ramuan Cahaya Bulan: campurkan dua bahan di kuali saat malam tiba.\n\nArtefak kristal di sudut ruangan akan merespons bila diaktifkan.";
        public float closeDistance = 3.5f;

        bool open;
        Transform player;

        public string GetPrompt(PlayerInteractor who)
        {
            return open ? "[E] Tutup buku" : "[E] Buka buku mantra";
        }

        public void Interact(PlayerInteractor who)
        {
            open = !open;
            player = who.transform;
            if (open) InteractionUI.ShowInfo(title, body);
            else InteractionUI.HideInfo();
        }

        void Update()
        {
            if (!open || player == null) return;
            if (Vector3.Distance(player.position, transform.position) > closeDistance)
            {
                open = false;
                InteractionUI.HideInfo();
            }
        }
    }
}
