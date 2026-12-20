using System.Collections;
using UnityEngine;

namespace Apothecary
{
    /// <summary>
    /// Menghubungkan script dengan shader cairan ramuan (Shader Graph).
    /// Nama Reference di Shader Graph harus persis: _LiquidColor, _Glow, _FillAmount.
    /// </summary>
    public class PotionMaterialController : MonoBehaviour
    {
        public Renderer targetRenderer;
        public int materialIndex = 0;

        static readonly int LiquidColorId = Shader.PropertyToID("_LiquidColor");
        static readonly int GlowId = Shader.PropertyToID("_Glow");
        static readonly int FillId = Shader.PropertyToID("_FillAmount");

        Material mat;
        float baseGlow = 0.6f;
        Coroutine pulseRoutine;

        void Awake()
        {
            if (targetRenderer == null) targetRenderer = GetComponent<Renderer>();
            if (targetRenderer == null) return;
            var mats = targetRenderer.materials;   // membuat instance material milik objek ini
            materialIndex = Mathf.Clamp(materialIndex, 0, mats.Length - 1);
            mat = mats[materialIndex];
            if (mat.HasProperty(GlowId)) baseGlow = mat.GetFloat(GlowId);
        }

        public void SetColor(Color c)
        {
            if (mat != null && mat.HasProperty(LiquidColorId)) mat.SetColor(LiquidColorId, c);
        }

        public void SetFill(float v01)
        {
            if (mat != null && mat.HasProperty(FillId)) mat.SetFloat(FillId, Mathf.Clamp01(v01));
        }

        public void Pulse(float seconds = 1f, float peak = 3f)
        {
            if (mat == null || !mat.HasProperty(GlowId)) return;
            if (pulseRoutine != null) StopCoroutine(pulseRoutine);
            pulseRoutine = StartCoroutine(PulseRoutine(seconds, peak));
        }

        IEnumerator PulseRoutine(float seconds, float peak)
        {
            float t = 0f;
            while (t < seconds)
            {
                t += Time.deltaTime;
                float k = Mathf.Sin(Mathf.Clamp01(t / seconds) * Mathf.PI);
                mat.SetFloat(GlowId, Mathf.Lerp(baseGlow, peak, k));
                yield return null;
            }
            mat.SetFloat(GlowId, baseGlow);
            pulseRoutine = null;
        }

        void OnDestroy()
        {
            if (mat != null) Destroy(mat);
        }
    }
}
