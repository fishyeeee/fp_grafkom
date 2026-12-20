using UnityEngine;

namespace Apothecary
{
    /// <summary>
    /// Interaksi 4: mengaktifkan artefak kristal. Menggerakkan parameter shader _Active (kristal)
    /// dan _Dissolve (rune), menyalakan lampu, serta memicu partikel burst dan ambient.
    /// Nama Reference di Shader Graph harus persis: _Active dan _Dissolve (0 = tampak, 1 = hilang).
    /// </summary>
    public class ArtifactActivator : MonoBehaviour, IInteractable
    {
        public Renderer[] crystalRenderers;
        public Renderer[] runeRenderers;
        public Light glowLight;
        public float lightMax = 3f;
        public ParticleSystem burst;
        public ParticleSystem ambientSparkles;
        public float transitionSeconds = 1.4f;
        public bool requireNight = false;

        static readonly int ActiveId = Shader.PropertyToID("_Active");
        static readonly int DissolveId = Shader.PropertyToID("_Dissolve");

        Material[] crystalMats, runeMats;
        bool active;
        float t;

        void Awake()
        {
            crystalMats = Instances(crystalRenderers);
            runeMats = Instances(runeRenderers);
            Apply();
        }

        static Material[] Instances(Renderer[] rs)
        {
            if (rs == null) return new Material[0];
            var list = new Material[rs.Length];
            for (int i = 0; i < rs.Length; i++) list[i] = rs[i] != null ? rs[i].material : null;
            return list;
        }

        void Update()
        {
            float goal = active ? 1f : 0f;
            if (!Mathf.Approximately(t, goal))
            {
                t = Mathf.MoveTowards(t, goal, Time.deltaTime / Mathf.Max(0.01f, transitionSeconds));
                Apply();
            }
        }

        void Apply()
        {
            foreach (var m in crystalMats) if (m != null && m.HasProperty(ActiveId)) m.SetFloat(ActiveId, t);
            foreach (var m in runeMats) if (m != null && m.HasProperty(DissolveId)) m.SetFloat(DissolveId, 1f - t);
            if (glowLight != null)
            {
                glowLight.intensity = lightMax * t;
                glowLight.enabled = t > 0.01f;
            }
        }

        public string GetPrompt(PlayerInteractor who)
        {
            return active ? "[E] Redupkan artefak" : "[E] Aktifkan artefak";
        }

        public void Interact(PlayerInteractor who)
        {
            if (requireNight && LightingModeManager.Instance != null && !LightingModeManager.Instance.IsNight)
            {
                InteractionUI.Toast("Artefak hanya merespons saat malam");
                return;
            }

            active = !active;
            if (active)
            {
                if (burst != null) burst.Play();
                if (ambientSparkles != null) ambientSparkles.Play();
                InteractionUI.Toast("Artefak bergetar dan menyala");
            }
            else
            {
                if (ambientSparkles != null) ambientSparkles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        void OnDestroy()
        {
            foreach (var m in crystalMats) if (m != null) Destroy(m);
            foreach (var m in runeMats) if (m != null) Destroy(m);
        }
    }
}
