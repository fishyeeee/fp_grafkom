using UnityEngine;

namespace Apothecary
{
    /// <summary>
    /// Interaksi 2: menyalakan dan memadamkan lilin (lampu + partikel api).
    /// </summary>
    public class CandleToggle : MonoBehaviour, IInteractable
    {
        public Light flameLight;
        public ParticleSystem flame;
        public bool startLit = true;

        bool lit;

        void Start() { SetLit(startLit); }

        public string GetPrompt(PlayerInteractor who)
        {
            return lit ? "[E] Padamkan lilin" : "[E] Nyalakan lilin";
        }

        public void Interact(PlayerInteractor who) { SetLit(!lit); }

        void SetLit(bool value)
        {
            lit = value;
            if (flameLight != null) flameLight.enabled = value;
            if (flame != null)
            {
                if (value) flame.Play();
                else flame.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }
}
