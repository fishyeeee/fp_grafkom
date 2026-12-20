using System.Collections.Generic;
using UnityEngine;

namespace Apothecary
{
    /// <summary>
    /// Interaksi 3: meracik ramuan di kuali. Player membawa bahan lalu memasukkannya.
    /// Warna cairan (shader) berubah mengikuti campuran bahan dan efek burst keluar saat ramuan jadi.
    /// </summary>
    public class CauldronBrew : MonoBehaviour, IInteractable
    {
        public int ingredientsNeeded = 2;
        public PotionMaterialController liquid;
        public ParticleSystem successBurst;
        public ParticleSystem steam;
        public Light liquidLight;

        readonly List<string> names = new List<string>();
        readonly List<Color> colors = new List<Color>();

        public string GetPrompt(PlayerInteractor who)
        {
            if (!who.HasHeld)
                return "Kuali (" + colors.Count + "/" + ingredientsNeeded + "): ambil bahan dari rak dulu";
            return "[E] Masukkan " + who.HeldName + " (" + (colors.Count + 1) + "/" + ingredientsNeeded + ")";
        }

        public void Interact(PlayerInteractor who)
        {
            if (!who.HasHeld)
            {
                InteractionUI.Toast("Ambil bahan dari rak terlebih dahulu");
                return;
            }

            names.Add(who.HeldName);
            colors.Add(who.HeldColor);
            who.ClearHeld();

            Color mix = Average(colors);
            ApplyColor(mix);
            if (liquid != null) liquid.Pulse(0.8f, 2.5f);

            if (colors.Count >= ingredientsNeeded) Finish(mix);
            else InteractionUI.Toast("Ditambahkan ke kuali: " + names[names.Count - 1]);
        }

        void Finish(Color mix)
        {
            if (successBurst != null)
            {
                var main = successBurst.main;
                main.startColor = mix;
                successBurst.Play();
            }
            if (liquid != null) liquid.Pulse(1.6f, 4f);

            InteractionUI.Toast("Ramuan jadi: " + string.Join(" + ", names));
            names.Clear();
            colors.Clear();
        }

        void ApplyColor(Color c)
        {
            if (liquid != null) liquid.SetColor(c);
            if (liquidLight != null) liquidLight.color = c;
            if (steam != null)
            {
                var main = steam.main;
                Color tint = Color.Lerp(new Color(0.7f, 0.7f, 0.75f, 0.35f), c, 0.45f);
                tint.a = 0.35f;
                main.startColor = tint;
            }
        }

        static Color Average(List<Color> list)
        {
            Color sum = Color.black;
            foreach (var c in list) sum += c;
            sum /= Mathf.Max(1, list.Count);
            sum.a = 1f;
            return sum;
        }
    }
}
