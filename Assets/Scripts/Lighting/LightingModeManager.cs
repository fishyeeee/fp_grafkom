using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Apothecary
{
    /// <summary>
    /// Mengganti dua kondisi pencahayaan (Day dan Magical Night) saat aplikasi berjalan.
    /// Yang berubah: intensitas Sun/Moon, lampu pendukung, ambient, fog, skybox, bobot Volume post-processing,
    /// dan objek khusus siang atau malam.
    ///
    /// Catatan teknik: lightmap yang sudah di-bake TIDAK ikut berubah. Karena itu bake hanya dipakai untuk
    /// ambient/indirect netral yang redup, sedangkan cahaya utama siang dan malam dibuat real-time.
    /// </summary>
    public class LightingModeManager : MonoBehaviour
    {
        public static LightingModeManager Instance { get; private set; }
        public event Action<bool> ModeChanged;   // true = malam

        [Header("Mode")]
        public bool startAtNight = false;
        public float transitionSeconds = 2.5f;
        public bool allowQuickKey = true;        // tombol L

        [Header("Cahaya utama")]
        public Light sunLight;
        public float sunIntensity = 2.2f;
        public Light moonLight;
        public float moonIntensity = 0.6f;

        [Header("Cahaya pendukung (intensitas awal dianggap nilai maksimum)")]
        public Light[] dayLights;
        public Light[] nightLights;

        [Header("Lingkungan")]
        public Color dayAmbient = new Color(0.55f, 0.50f, 0.42f);
        public Color nightAmbient = new Color(0.06f, 0.07f, 0.16f);
        public bool controlFog = true;
        public Color dayFogColor = new Color(0.85f, 0.78f, 0.65f);
        public Color nightFogColor = new Color(0.08f, 0.06f, 0.16f);
        public float dayFogDensity = 0.008f;
        public float nightFogDensity = 0.03f;
        public Material daySkybox;
        public Material nightSkybox;

        [Header("Post-processing")]
        [Tooltip("Volume global malam (priority lebih tinggi dari volume siang). Bobotnya dianimasikan 0 sampai 1.")]
        public Volume nightVolume;

        [Header("Objek khusus")]
        public GameObject[] dayObjects;
        public GameObject[] nightObjects;

        float t, target;
        float[] dayMax, nightMax;
        bool skyIsNight, dayObjOn = true, nightObjOn = true;

        public bool IsNight { get { return target > 0.5f; } }
        public float Blend { get { return t; } }

        void Awake()
        {
            Instance = this;
            dayMax = CacheMax(dayLights);
            nightMax = CacheMax(nightLights);
            t = target = startAtNight ? 1f : 0f;
            Apply(true);
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        void Update()
        {
            if (allowQuickKey && GameInput.Down(GameKey.QuickLight)) Toggle();

            if (!Mathf.Approximately(t, target))
            {
                t = Mathf.MoveTowards(t, target, Time.deltaTime / Mathf.Max(0.01f, transitionSeconds));
                Apply(false);
            }
        }

        public void Toggle() { SetNight(!IsNight); }

        public void SetNight(bool night)
        {
            if (night == IsNight && Mathf.Approximately(t, target)) return;
            target = night ? 1f : 0f;
            if (ModeChanged != null) ModeChanged.Invoke(night);
        }

        static float[] CacheMax(Light[] lights)
        {
            if (lights == null) return new float[0];
            var arr = new float[lights.Length];
            for (int i = 0; i < lights.Length; i++)
                arr[i] = lights[i] != null ? lights[i].intensity : 0f;
            return arr;
        }

        static void Scale(Light[] lights, float[] max, float k)
        {
            if (lights == null) return;
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] == null) continue;
                lights[i].intensity = max[i] * k;
                lights[i].enabled = k > 0.01f;
            }
        }

        static void SetGroup(GameObject[] objs, bool on, ref bool state, bool force)
        {
            if (objs == null || (!force && state == on)) return;
            state = on;
            foreach (var o in objs) if (o != null) o.SetActive(on);
        }

        void Apply(bool force)
        {
            float e = Mathf.SmoothStep(0f, 1f, t);

            if (sunLight != null)
            {
                sunLight.intensity = Mathf.Lerp(sunIntensity, 0f, e);
                sunLight.enabled = sunLight.intensity > 0.01f;
            }
            if (moonLight != null)
            {
                moonLight.intensity = Mathf.Lerp(0f, moonIntensity, e);
                moonLight.enabled = moonLight.intensity > 0.01f;
            }

            Scale(dayLights, dayMax, 1f - e);
            Scale(nightLights, nightMax, e);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Color.Lerp(dayAmbient, nightAmbient, e);

            if (controlFog)
            {
                RenderSettings.fog = true;
                RenderSettings.fogMode = FogMode.ExponentialSquared;
                RenderSettings.fogColor = Color.Lerp(dayFogColor, nightFogColor, e);
                RenderSettings.fogDensity = Mathf.Lerp(dayFogDensity, nightFogDensity, e);
            }

            if (nightVolume != null) nightVolume.weight = e;

            bool wantNightSky = e >= 0.5f;
            if (force || wantNightSky != skyIsNight)
            {
                skyIsNight = wantNightSky;
                Material m = wantNightSky ? nightSkybox : daySkybox;
                if (m != null)
                {
                    RenderSettings.skybox = m;
                    DynamicGI.UpdateEnvironment();
                }
            }

            SetGroup(dayObjects, e < 0.999f, ref dayObjOn, force);
            SetGroup(nightObjects, e > 0.001f, ref nightObjOn, force);
        }
    }
}
