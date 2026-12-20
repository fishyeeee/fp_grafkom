namespace Apothecary
{
    /// <summary>
    /// Semua objek yang bisa dikenai tombol E mengimplementasikan interface ini.
    /// GetPrompt dipanggil tiap frame saat objek ditatap; return null atau kosong untuk menyembunyikan petunjuk.
    /// </summary>
    public interface IInteractable
    {
        string GetPrompt(PlayerInteractor who);
        void Interact(PlayerInteractor who);
    }
}
