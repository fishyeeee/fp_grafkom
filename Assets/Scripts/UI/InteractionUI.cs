using UnityEngine;

namespace Apothecary
{
    /// <summary>
    /// UI sederhana berbasis IMGUI (tanpa Canvas, tanpa setup): crosshair, petunjuk interaksi,
    /// panel kontrol, toast, dan panel informasi. Boleh diganti Canvas/TMP nanti bila ingin tampilan lebih rapi.
    /// Cukup taruh satu komponen ini di scene.
    /// </summary>
    public class InteractionUI : MonoBehaviour
    {
        static InteractionUI inst;

        [Header("Teks")]
        public string sceneTitle = "The Midnight Apothecary";
        [TextArea(5, 12)]
        public string controlsText =
            "WASD : Berjalan\nMouse : Melihat\nShift : Berlari\nE : Interaksi\n" +
            "L : Ganti siang/malam (cepat)\n1-3 : Sudut kamera, 0 : kembali\n" +
            "P : Info FPS, B : Benchmark 30 detik\nH : Tampil/sembunyi bantuan\nEsc : Lepas kursor";
        public float helpAutoHideSeconds = 12f;
        public float titleSeconds = 5f;

        string prompt, held, toast, infoTitle, infoBody;
        float toastUntil, helpHideAt, startTime;
        bool infoOpen, helpOn = true;

        GUIStyle label, promptStyle, titleStyle, infoTitleStyle, infoBodyStyle;

        // ---------- API statis (aman dipanggil walau UI tidak ada di scene) ----------
        public static void SetPrompt(string t) { if (inst != null) inst.prompt = t; }
        public static void SetHeld(string t) { if (inst != null) inst.held = t; }
        public static void Toast(string t, float seconds = 2.6f)
        {
            if (inst == null) return;
            inst.toast = t;
            inst.toastUntil = Time.unscaledTime + seconds;
        }
        public static void ShowInfo(string title, string body)
        {
            if (inst == null) return;
            inst.infoTitle = title; inst.infoBody = body; inst.infoOpen = true;
        }
        public static void HideInfo() { if (inst != null) inst.infoOpen = false; }

        void Awake()
        {
            inst = this;
            startTime = Time.unscaledTime;
            helpHideAt = startTime + helpAutoHideSeconds;
        }

        void OnDestroy() { if (inst == this) inst = null; }

        void Update()
        {
            if (GameInput.Down(GameKey.Help))
            {
                helpOn = !helpOn;
                helpHideAt = float.PositiveInfinity;
            }
            if (helpOn && Time.unscaledTime > helpHideAt) helpOn = false;
        }

        // ---------- Gambar ----------
        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;

            float s = Mathf.Max(0.5f, Screen.height / 1080f);
            float W = Screen.width, H = Screen.height;
            EnsureStyles(s);

            bool hasPrompt = !string.IsNullOrEmpty(prompt);

            // Crosshair
            float size = (hasPrompt ? 12f : 6f) * s;
            Fill(new Rect(W / 2f - size / 2f, H / 2f - size / 2f, size, size),
                hasPrompt ? new Color(1f, 0.82f, 0.4f, 0.95f) : new Color(1f, 1f, 1f, 0.7f));

            // Petunjuk interaksi
            if (hasPrompt && !infoOpen)
                BoxText(W / 2f, H * 0.62f, prompt, promptStyle, 14f * s, new Color(0.05f, 0.04f, 0.1f, 0.75f));

            // Bahan yang dibawa
            if (!string.IsNullOrEmpty(held))
                BoxText(W * 0.5f, H - 90f * s, held, label, 12f * s, new Color(0.2f, 0.1f, 0.3f, 0.75f));

            // Toast
            if (Time.unscaledTime < toastUntil && !string.IsNullOrEmpty(toast))
                BoxText(W / 2f, H * 0.14f, toast, promptStyle, 14f * s, new Color(0.25f, 0.12f, 0.4f, 0.85f));

            // Judul scene (fade out)
            float age = Time.unscaledTime - startTime;
            if (age < titleSeconds)
            {
                float a = 1f - Mathf.Clamp01(age - (titleSeconds - 1.2f));
                var c = titleStyle.normal.textColor; c.a = a;
                titleStyle.normal.textColor = c;
                GUI.Label(new Rect(0, H * 0.28f, W, 100f * s), sceneTitle, titleStyle);
            }

            // Panel kontrol
            if (helpOn)
            {
                float pw = 460f * s;
                var content = new GUIContent(controlsText);
                float ph = label.CalcHeight(content, pw - 24f * s) + 24f * s;
                var r = new Rect(24f * s, 24f * s, pw, ph);
                Fill(r, new Color(0.05f, 0.04f, 0.1f, 0.7f));
                GUI.Label(new Rect(r.x + 12f * s, r.y + 12f * s, pw - 24f * s, ph - 12f * s), content, label);
            }

            // Panel informasi (buku mantra, dll.)
            if (infoOpen)
            {
                float pw = Mathf.Min(W * 0.6f, 900f * s);
                float tw = pw - 60f * s;
                var tc = new GUIContent(infoTitle);
                var bc = new GUIContent(infoBody);
                float th = infoTitleStyle.CalcHeight(tc, tw);
                float bh = infoBodyStyle.CalcHeight(bc, tw);
                float ph = th + bh + 110f * s;
                var r = new Rect((W - pw) / 2f, (H - ph) / 2f, pw, ph);
                Fill(r, new Color(0.09f, 0.06f, 0.14f, 0.92f));
                Fill(new Rect(r.x, r.y, r.width, 4f * s), new Color(0.75f, 0.55f, 1f, 1f));
                GUI.Label(new Rect(r.x + 30f * s, r.y + 28f * s, tw, th), tc, infoTitleStyle);
                GUI.Label(new Rect(r.x + 30f * s, r.y + 28f * s + th + 12f * s, tw, bh), bc, infoBodyStyle);
                GUI.Label(new Rect(r.x + 30f * s, r.yMax - 44f * s, tw, 30f * s), "[E] Tutup", label);
            }
        }

        void EnsureStyles(float s)
        {
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperLeft, wordWrap = true };
                label.normal.textColor = Color.white;

                promptStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, wordWrap = false, fontStyle = FontStyle.Bold };
                promptStyle.normal.textColor = new Color(1f, 0.92f, 0.75f);

                titleStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                titleStyle.normal.textColor = new Color(0.85f, 0.7f, 1f, 1f);

                infoTitleStyle = new GUIStyle(GUI.skin.label) { wordWrap = true, fontStyle = FontStyle.Bold };
                infoTitleStyle.normal.textColor = new Color(0.85f, 0.7f, 1f);

                infoBodyStyle = new GUIStyle(GUI.skin.label) { wordWrap = true };
                infoBodyStyle.normal.textColor = new Color(0.95f, 0.93f, 1f);
            }
            label.fontSize = Mathf.RoundToInt(22f * s);
            promptStyle.fontSize = Mathf.RoundToInt(26f * s);
            titleStyle.fontSize = Mathf.RoundToInt(64f * s);
            infoTitleStyle.fontSize = Mathf.RoundToInt(36f * s);
            infoBodyStyle.fontSize = Mathf.RoundToInt(24f * s);
        }

        static void Fill(Rect r, Color c)
        {
            var prev = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = prev;
        }

        static void BoxText(float cx, float y, string text, GUIStyle st, float pad, Color bg)
        {
            var content = new GUIContent(text);
            Vector2 sz = st.CalcSize(content);
            var r = new Rect(cx - sz.x / 2f - pad, y, sz.x + pad * 2f, sz.y + pad);
            Fill(r, bg);
            GUI.Label(new Rect(r.x + pad, r.y + pad / 2f, sz.x + 2f, sz.y), content, st);
        }
    }
}
