using UnityEngine;

namespace Apothecary
{
    /// <summary>Membuat intensitas lampu berkedip halus seperti api lilin.</summary>
    [RequireComponent(typeof(Light))]
    public class CandleFlicker : MonoBehaviour
    {
        public float amplitude = 0.25f;
        public float speed = 4f;

        Light l;
        float baseIntensity, seed;

        void Awake()
        {
            l = GetComponent<Light>();
            baseIntensity = l.intensity;
            seed = Random.value * 100f;
        }

        void Update()
        {
            if (!l.enabled) return;
            float n = Mathf.PerlinNoise(seed, Time.time * speed);
            l.intensity = baseIntensity * (1f + (n - 0.5f) * 2f * amplitude);
        }
    }
}
