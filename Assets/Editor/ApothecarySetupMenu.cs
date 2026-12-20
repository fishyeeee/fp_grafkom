using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Apothecary.EditorTools
{
    /// <summary>
    /// Menu bantu: Apothecary > ... Mempercepat setup folder, player, lighting rig, dan post-processing.
    /// Jalankan berurutan 1 sampai 4 pada scene kosong URP.
    /// </summary>
    public static class ApothecarySetupMenu
    {
        // ---------------------------------------------------------------- 1. Folder
        [MenuItem("Apothecary/1. Create Folder Structure")]
        static void CreateFolders()
        {
            string[] folders =
            {
                "Assets/Art/Models", "Assets/Art/Textures/Custom", "Assets/Art/Textures/PBR_External",
                "Assets/Art/Materials", "Assets/Art/Prefabs", "Assets/Shaders", "Assets/VFX/Particles",
                "Assets/Scenes", "Assets/Audio", "Assets/ThirdParty", "Assets/Settings/PostProcessing",
                "Assets/Lighting"
            };
            foreach (var f in folders) EnsureFolder(f);
            AssetDatabase.Refresh();
            Debug.Log("[Apothecary] Struktur folder dibuat.");
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
            string name = System.IO.Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }

        // ---------------------------------------------------------------- 2. Player + manager
        [MenuItem("Apothecary/2. Create Player Rig + Managers")]
        static void CreatePlayerRig()
        {
            var player = new GameObject("Player");
            Undo.RegisterCreatedObjectUndo(player, "Create Player Rig");

            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f; cc.radius = 0.3f; cc.center = new Vector3(0f, 0.9f, 0f);
            cc.stepOffset = 0.3f; cc.skinWidth = 0.03f;

            var pivot = new GameObject("CameraPivot");
            pivot.transform.SetParent(player.transform, false);
            pivot.transform.localPosition = new Vector3(0f, 1.6f, 0f);

            var camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            camGO.transform.SetParent(pivot.transform, false);
            var cam = camGO.AddComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            cam.fieldOfView = 70f;
            camGO.AddComponent<AudioListener>();
            var urp = camGO.AddComponent<UniversalAdditionalCameraData>();
            urp.renderPostProcessing = true;

            var fpc = player.AddComponent<FirstPersonController>();
            fpc.cameraPivot = pivot.transform;
            var inter = player.AddComponent<PlayerInteractor>();
            inter.viewCamera = cam;
            inter.controller = fpc;

            var mgr = GameObject.Find("_Managers");
            if (mgr == null)
            {
                mgr = new GameObject("_Managers");
                Undo.RegisterCreatedObjectUndo(mgr, "Create Managers");
            }
            if (mgr.GetComponent<InteractionUI>() == null) mgr.AddComponent<InteractionUI>();
            if (mgr.GetComponent<PerfOverlay>() == null) mgr.AddComponent<PerfOverlay>();
            if (mgr.GetComponent<LightingModeManager>() == null) mgr.AddComponent<LightingModeManager>();
            var show = mgr.GetComponent<CameraShowcase>();
            if (show == null) show = mgr.AddComponent<CameraShowcase>();
            show.playerCamera = cam;
            show.controller = fpc;

            foreach (var c in Camera.allCameras)
            {
                if (c != cam && c.CompareTag("MainCamera"))
                    Debug.LogWarning("[Apothecary] Hapus Main Camera bawaan scene ('" + c.name + "') agar tidak ada dua kamera/AudioListener.");
            }

            Selection.activeGameObject = player;
            Debug.Log("[Apothecary] Player dan _Managers dibuat. Pindahkan Player ke titik masuk toko.");
        }

        // ---------------------------------------------------------------- 3. Lighting rig
        [MenuItem("Apothecary/3. Create Lighting Rig (Sun + Moon)")]
        static void CreateLightingRig()
        {
            var root = new GameObject("Lighting");
            Undo.RegisterCreatedObjectUndo(root, "Create Lighting Rig");

            Light sun = MakeDirectional(root.transform, "Sun_Directional",
                new Color(1f, 0.88f, 0.7f), 2.2f, Quaternion.Euler(48f, -35f, 0f));
            Light moon = MakeDirectional(root.transform, "Moon_Directional",
                new Color(0.45f, 0.55f, 1f), 0.6f, Quaternion.Euler(38f, 150f, 0f));
            moon.enabled = false;
            RenderSettings.sun = sun;

            var mgr = Object.FindFirstObjectByType<LightingModeManager>();
            if (mgr != null)
            {
                mgr.sunLight = sun;
                mgr.moonLight = moon;
                EditorUtility.SetDirty(mgr);
            }
            else Debug.LogWarning("[Apothecary] LightingModeManager belum ada. Jalankan menu 2 dulu lalu isi Sun/Moon manual.");

            Debug.Log("[Apothecary] Sun dan Moon dibuat. Hapus 'Directional Light' bawaan scene bila masih ada.");
        }

        static Light MakeDirectional(Transform parent, string name, Color color, float intensity, Quaternion rot)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.rotation = rot;
            var l = go.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = color;
            l.intensity = intensity;
            l.shadows = LightShadows.Soft;
            l.lightmapBakeType = LightmapBakeType.Realtime;
            return l;
        }

        // ---------------------------------------------------------------- 4. Post-processing
        [MenuItem("Apothecary/4. Create Post-Processing Volumes (Day + Night)")]
        static void CreatePostProcessing()
        {
            EnsureFolder("Assets/Settings/PostProcessing");
            VolumeProfile day = BuildProfile("Assets/Settings/PostProcessing/PP_Day.asset", true);
            VolumeProfile night = BuildProfile("Assets/Settings/PostProcessing/PP_Night.asset", false);

            var root = new GameObject("PostProcessing");
            Undo.RegisterCreatedObjectUndo(root, "Create Post Processing");
            MakeVolume(root.transform, "Global Volume Day", day, 0f, 1f);
            Volume vn = MakeVolume(root.transform, "Global Volume Night", night, 1f, 0f);

            var mgr = Object.FindFirstObjectByType<LightingModeManager>();
            if (mgr != null)
            {
                mgr.nightVolume = vn;
                EditorUtility.SetDirty(mgr);
            }
            Debug.Log("[Apothecary] Volume Day dan Night dibuat. Tambahkan Depth of Field manual bila perlu, dan SSAO di Renderer.");
        }

        static Volume MakeVolume(Transform parent, string name, VolumeProfile profile, float priority, float weight)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var v = go.AddComponent<Volume>();
            v.isGlobal = true;
            v.sharedProfile = profile;
            v.priority = priority;
            v.weight = weight;
            return v;
        }

        static VolumeProfile BuildProfile(string path, bool day)
        {
            var existing = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (existing != null) return existing;

            var p = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(p, path);

            var tm = AddComponent<Tonemapping>(p);
            tm.mode.Override(TonemappingMode.ACES);

            var bloom = AddComponent<Bloom>(p);
            bloom.threshold.Override(day ? 1.1f : 0.9f);
            bloom.intensity.Override(day ? 0.25f : 0.9f);
            bloom.scatter.Override(0.65f);
            bloom.tint.Override(day ? Color.white : new Color(0.75f, 0.65f, 1f));

            var ca = AddComponent<ColorAdjustments>(p);
            ca.postExposure.Override(day ? 0.1f : -0.2f);
            ca.contrast.Override(day ? 8f : 15f);
            ca.saturation.Override(day ? 8f : 12f);
            ca.colorFilter.Override(day ? new Color(1f, 0.95f, 0.85f) : new Color(0.8f, 0.85f, 1f));

            var vg = AddComponent<Vignette>(p);
            vg.intensity.Override(day ? 0.2f : 0.35f);
            vg.smoothness.Override(0.4f);

            EditorUtility.SetDirty(p);
            AssetDatabase.SaveAssets();
            return p;
        }

        static T AddComponent<T>(VolumeProfile p) where T : VolumeComponent
        {
            var c = p.Add<T>(true);
            AssetDatabase.AddObjectToAsset(c, p);
            return c;
        }
    }
}
