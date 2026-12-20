using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Apothecary
{
    /// <summary>
    /// Overlay FPS (tombol P) dan benchmark otomatis (tombol B).
    /// Benchmark merekam frame time selama beberapa detik pada titik kamera preset 1 (bila ada),
    /// lalu menulis ringkasan ke benchmark_results.txt di Application.persistentDataPath.
    /// Ubah runLabel sebelum Play/Build: SEBELUM atau SESUDAH_Opt1, dst.
    /// Ukur di BUILD, bukan di Editor, agar hasilnya representatif.
    /// </summary>
    public class PerfOverlay : MonoBehaviour
    {
        public bool visibleOnStart = false;
        public float benchmarkSeconds = 30f;
        public string runLabel = "SEBELUM";
        public bool snapToCameraPreset1 = true;
        public bool disableVSyncDuringBenchmark = true;

        bool visible;
        float accTime; int accFrames;
        string hud = "";
        bool benchmarking; float benchLeft;
        readonly List<float> frameMs = new List<float>(4096);
        string lastResult = ""; float lastResultUntil;
        int prevVSync, prevTarget;
        GUIStyle style;

        void Start() { visible = visibleOnStart; }

        void Update()
        {
            if (GameInput.Down(GameKey.Perf)) visible = !visible;
            if (GameInput.Down(GameKey.Benchmark) && !benchmarking) StartBenchmark();

            float dt = Time.unscaledDeltaTime;
            accTime += dt; accFrames++;
            if (accTime >= 0.5f)
            {
                float fps = accFrames / accTime;
                float ms = 1000f * accTime / accFrames;
                hud = "FPS " + fps.ToString("F0") + "   |   " + ms.ToString("F1") + " ms\n" +
                      Screen.width + "x" + Screen.height + "   Quality: " + QualitySettings.names[QualitySettings.GetQualityLevel()] +
                      (benchmarking ? "\nBENCHMARK " + runLabel + ": " + benchLeft.ToString("F0") + " dtk" : "");
                accTime = 0f; accFrames = 0;
            }

            if (benchmarking)
            {
                frameMs.Add(dt * 1000f);
                benchLeft -= dt;
                if (benchLeft <= 0f) FinishBenchmark();
            }
        }

        void StartBenchmark()
        {
            frameMs.Clear();
            benchLeft = benchmarkSeconds;
            if (snapToCameraPreset1 && CameraShowcase.Instance != null) CameraShowcase.Instance.ShowPreset(0, true);
            if (disableVSyncDuringBenchmark)
            {
                prevVSync = QualitySettings.vSyncCount;
                prevTarget = Application.targetFrameRate;
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = -1;
            }
            benchmarking = true;
            visible = true;
        }

        void FinishBenchmark()
        {
            benchmarking = false;
            if (disableVSyncDuringBenchmark)
            {
                QualitySettings.vSyncCount = prevVSync;
                Application.targetFrameRate = prevTarget;
            }

            int n = frameMs.Count;
            if (n == 0) return;

            float total = 0f;
            foreach (float f in frameMs) total += f;
            float avgMs = total / n;
            frameMs.Sort();
            float worst = frameMs[n - 1];
            int idx = Mathf.Clamp(Mathf.CeilToInt(n * 0.99f) - 1, 0, n - 1);
            float p99 = frameMs[idx];

            string line = "[" + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] " + runLabel +
                " | " + Screen.width + "x" + Screen.height +
                " | Quality=" + QualitySettings.names[QualitySettings.GetQualityLevel()] +
                " | GPU=" + SystemInfo.graphicsDeviceName +
                " | CPU=" + SystemInfo.processorType +
                " | frames=" + n +
                " | AvgFPS=" + (1000f / avgMs).ToString("F1") +
                " | AvgMs=" + avgMs.ToString("F2") +
                " | 1%LowFPS=" + (1000f / p99).ToString("F1") +
                " | WorstMs=" + worst.ToString("F2");

            string path = Path.Combine(Application.persistentDataPath, "benchmark_results.txt");
            try { File.AppendAllText(path, line + "\n"); }
            catch (System.Exception e) { Debug.LogWarning("Gagal menulis benchmark: " + e.Message); }

            Debug.Log(line + "\nDisimpan di: " + path);
            lastResult = runLabel + ": Avg " + (1000f / avgMs).ToString("F1") + " FPS, " +
                         avgMs.ToString("F2") + " ms, 1% low " + (1000f / p99).ToString("F1") + " FPS\n(file: " + path + ")";
            lastResultUntil = Time.unscaledTime + 20f;
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            bool showResult = Time.unscaledTime < lastResultUntil;
            if (!visible && !showResult) return;

            float s = Mathf.Max(0.5f, Screen.height / 1080f);
            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label) { wordWrap = true };
                style.normal.textColor = new Color(0.8f, 1f, 0.8f);
            }
            style.fontSize = Mathf.RoundToInt(20f * s);

            string text = visible ? hud : "";
            if (showResult) text += (text.Length > 0 ? "\n" : "") + lastResult;

            float w = 520f * s;
            var content = new GUIContent(text);
            float h = style.CalcHeight(content, w - 20f * s) + 16f * s;
            var r = new Rect(Screen.width - w - 20f * s, 20f * s, w, h);

            var prev = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.65f);
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = prev;
            GUI.Label(new Rect(r.x + 10f * s, r.y + 8f * s, w - 20f * s, h), content, style);
        }
    }
}
