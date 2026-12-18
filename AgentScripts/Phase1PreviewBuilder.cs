using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Phase1PreviewBuilder
{
    const string Art = "Assets/Art";
    const string Platformer = Art + "/Environment/PlatformerKit";
    const string Nature = Art + "/Environment/NatureKit";
    const string PlayerModel = Art + "/Characters/Player/Models/character-medium.fbx";

    public static string Build()
    {
        EnsureFolders();
        ConfigureUiSprites();

        var skin = AssetDatabase.LoadAssetAtPath<Texture2D>(Art + "/Characters/Player/Skins/adventurer.png");
        var playerMat = CreatePlayerMaterial(skin);
        var sky = CreateSkybox();
        var portalMat = CreateEmissiveMaterial("Assets/Materials/M_GoalPortal.mat", new Color(0.25f, 0.85f, 1f), 3.2f);
        var ctrl = CreateAnimator();

        BuildScene(sky, playerMat, portalMat, ctrl);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return "Phase1 preview built";
    }

    static void EnsureFolders()
    {
        foreach (var p in new[] { "Assets/Materials", "Assets/Animations", "Assets/Scenes" })
            if (!AssetDatabase.IsValidFolder(p))
            {
                var parent = System.IO.Path.GetDirectoryName(p).Replace('\\', '/');
                AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(p));
            }
    }

    // ---------------------------------------------------------------- materials

    static Material CreatePlayerMaterial(Texture2D skin)
    {
        const string path = "Assets/Materials/M_Player.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.SetTexture("_BaseMap", skin);
        m.SetColor("_BaseColor", Color.white);
        m.SetFloat("_Smoothness", 0.15f);
        m.SetFloat("_Metallic", 0f);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Material CreateEmissiveMaterial(string path, Color color, float intensity)
    {
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.SetColor("_BaseColor", color * 0.5f);
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", color * intensity);
        m.SetFloat("_Smoothness", 0.6f);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Material CreateSkybox()
    {
        const string path = "Assets/Materials/M_Skybox_Stylized.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        var shader = Shader.Find("Skybox/Procedural");
        if (m == null)
        {
            m = new Material(shader);
            AssetDatabase.CreateAsset(m, path);
        }
        m.shader = shader;
        m.SetColor("_SkyTint", new Color(0.36f, 0.66f, 0.94f));
        m.SetColor("_GroundColor", new Color(0.34f, 0.42f, 0.30f));
        m.SetFloat("_AtmosphereThickness", 1.05f);
        m.SetFloat("_SkyExposure", 1.35f);
        m.SetFloat("_SunSize", 0.055f);
        m.SetFloat("_SunSizeConvergence", 2.5f);
        EditorUtility.SetDirty(m);
        return m;
    }

    // ---------------------------------------------------------------- animation

    static AnimationClip FindClip(string fbx, string clipName)
    {
        foreach (var a in AssetDatabase.LoadAllAssetsAtPath(fbx))
            if (a is AnimationClip c && c.name == clipName) return c;
        return null;
    }

    static AnimatorController CreateAnimator()
    {
        const string path = "Assets/Animations/PlayerAnimator.controller";
        var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (existing != null) return existing;

        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
        ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
        ctrl.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
        ctrl.AddParameter("Jump", AnimatorControllerParameterType.Trigger);

        var idleClip = FindClip(Art + "/Characters/Player/Animations/idle.fbx", "Root|Idle");
        var runClip = FindClip(Art + "/Characters/Player/Animations/run.fbx", "Root|Run");
        var jumpClip = FindClip(Art + "/Characters/Player/Animations/jump.fbx", "Root|Jump");
        if (idleClip != null) idleClip.wrapMode = WrapMode.Loop;
        if (runClip != null) runClip.wrapMode = WrapMode.Loop;

        var sm = ctrl.layers[0].stateMachine;
        var idle = sm.AddState("Idle");
        idle.motion = idleClip;
        var run = sm.AddState("Run");
        run.motion = runClip;
        var jump = sm.AddState("Jump");
        jump.motion = jumpClip;
        sm.defaultState = idle;

        var toRun = idle.AddTransition(run);
        toRun.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        toRun.hasExitTime = false;
        toRun.duration = 0.12f;

        var toIdle = run.AddTransition(idle);
        toIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        toIdle.hasExitTime = false;
        toIdle.duration = 0.12f;

        var toJump = sm.AddAnyStateTransition(jump);
        toJump.AddCondition(AnimatorConditionMode.If, 0f, "Jump");
        toJump.hasExitTime = false;
        toJump.duration = 0.06f;
        toJump.canTransitionToSelf = false;

        var jumpToIdle = jump.AddTransition(idle);
        jumpToIdle.hasExitTime = true;
        jumpToIdle.exitTime = 0.9f;
        jumpToIdle.duration = 0.1f;

        EditorUtility.SetDirty(ctrl);
        return ctrl;
    }

    // ---------------------------------------------------------------- ui import

    static void ConfigureUiSprites()
    {
        var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { Art + "/UI" });
        try
        {
            AssetDatabase.StartAssetEditing();
            foreach (var g in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(g);
                var ti = AssetImporter.GetAtPath(path) as TextureImporter;
                if (ti == null) continue;
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.filterMode = FilterMode.Bilinear;
                ti.maxTextureSize = 1024;
                ti.SaveAndReimport();
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }
    }

    // ---------------------------------------------------------------- scene

    static GameObject Spawn(string assetPath, string name, Vector3 pos, Vector3 euler, float scale, Transform parent)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (prefab == null)
        {
            Debug.LogWarning("Phase1: missing " + assetPath);
            return null;
        }
        var go = (GameObject)UnityEngine.Object.Instantiate(prefab);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localEulerAngles = euler;
        go.transform.localScale = Vector3.one * scale;
        return go;
    }

    static GameObject SpawnPlatformer(string name, Vector3 pos, Vector3 euler, float scale, Transform parent)
        => Spawn(Platformer + "/" + name + ".fbx", name, pos, euler, scale, parent);

    static GameObject SpawnPlatformer(string assetName, string objName, Vector3 pos, Vector3 euler, float scale, Transform parent)
        => Spawn(Platformer + "/" + assetName + ".fbx", objName, pos, euler, scale, parent);

    static GameObject SpawnNature(string name, Vector3 pos, Vector3 euler, float scale, Transform parent)
        => Spawn(Nature + "/" + name + ".fbx", name, pos, euler, scale, parent);

    static Sprite LoadSprite(string path)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        return s;
    }

    static void BuildScene(Material sky, Material playerMat, Material portalMat, AnimatorController ctrl)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        RenderSettings.skybox = sky;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.52f, 0.70f, 0.88f);
        RenderSettings.ambientEquatorColor = new Color(0.62f, 0.62f, 0.56f);
        RenderSettings.ambientGroundColor = new Color(0.28f, 0.30f, 0.24f);
        RenderSettings.ambientIntensity = 1.05f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.0065f;
        RenderSettings.fogColor = new Color(0.62f, 0.78f, 0.90f);

        var sunGo = new GameObject("Sun (Directional)");
        var sun = sunGo.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(1f, 0.93f, 0.78f);
        sun.intensity = 1.65f;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.72f;
        sunGo.transform.rotation = Quaternion.Euler(48f, -36f, 0f);
        RenderSettings.sun = sun;

        var fillGo = new GameObject("Fill Light (Cool)");
        var fill = fillGo.AddComponent<Light>();
        fill.type = LightType.Directional;
        fill.color = new Color(0.55f, 0.72f, 1f);
        fill.intensity = 0.35f;
        fill.shadows = LightShadows.None;
        fillGo.transform.rotation = Quaternion.Euler(18f, 145f, 0f);

        // Post processing profile
        var profile = ScriptableObject.CreateInstance<VolumeProfile>();
        const string profilePath = "Assets/Materials/PreviewPostProfile.asset";
        AssetDatabase.DeleteAsset(profilePath);
        AssetDatabase.CreateAsset(profile, profilePath);
        var bloom = profile.Add<Bloom>(true);
        bloom.intensity.value = 0.65f;
        bloom.threshold.value = 1.05f;
        bloom.scatter.value = 0.62f;
        var tone = profile.Add<Tonemapping>(true);
        tone.mode.value = TonemappingMode.ACES;
        var grade = profile.Add<ColorAdjustments>(true);
        grade.postExposure.value = 0.12f;
        grade.saturation.value = 14f;
        grade.contrast.value = 6f;
        AssetDatabase.SaveAssets();

        var volGo = new GameObject("Global Volume");
        var vol = volGo.AddComponent<Volume>();
        vol.isGlobal = true;
        vol.priority = 0f;
        vol.profile = profile;

        // Camera
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.fieldOfView = 50f;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 400f;
        cam.clearFlags = CameraClearFlags.Skybox;
        camGo.AddComponent<AudioListener>();
        var camData = camGo.GetComponent<UniversalAdditionalCameraData>();
        if (camData == null) camData = camGo.AddComponent<UniversalAdditionalCameraData>();
        camData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        camData.renderPostProcessing = true;
        var camPos = new Vector3(4.8f, 6.8f, -12.5f);
        var camTarget = new Vector3(4.6f, 1.9f, 1.6f);
        camGo.transform.position = camPos;
        camGo.transform.rotation = Quaternion.LookRotation(camTarget - camPos);

        // Islands / platforms
        var env = new GameObject("Environment").transform;
        var island = new GameObject("Island (Grass Blocks)").transform;
        island.SetParent(env, false);
        for (int ix = -1; ix <= 1; ix++)
            for (int iz = -1; iz <= 1; iz++)
                SpawnPlatformer("block-grass-large", new Vector3(ix * 2.08f, -1f, iz * 2.08f), Vector3.zero, 1f, island);

        SpawnNature("cliff_large_rock", new Vector3(0f, -2.9f, 0f), new Vector3(0f, 25f, 0f), 2.4f, env);
        SpawnNature("rock_smallA", new Vector3(4.6f, -1.4f, 3.8f), new Vector3(0f, 40f, 15f), 1.8f, env);
        SpawnNature("rock_smallA", new Vector3(-4.9f, -0.8f, 3.2f), new Vector3(10f, 120f, 0f), 1.3f, env);

        var platforms = new GameObject("Floating Platforms").transform;
        platforms.SetParent(env, false);
        SpawnPlatformer("block-grass-large", new Vector3(6.2f, 0f, 1.0f), Vector3.zero, 1f, platforms);
        SpawnPlatformer("block-grass-large", new Vector3(9.2f, 1.2f, 2.2f), Vector3.zero, 1f, platforms);
        SpawnPlatformer("block-grass-large", new Vector3(12.2f, 2.4f, 3.2f), Vector3.zero, 1f, platforms);

        // Props
        var props = new GameObject("Props & Foliage").transform;
        props.SetParent(env, false);
        SpawnPlatformer("tree", new Vector3(-2.55f, 0f, -2.3f), new Vector3(0f, 25f, 0f), 1.35f, props);
        SpawnPlatformer("tree-pine", new Vector3(2.55f, 0f, -2.6f), new Vector3(0f, -20f, 0f), 1.2f, props);
        SpawnNature("tree_default", new Vector3(-2.7f, 0f, 2.55f), new Vector3(0f, 70f, 0f), 1.25f, props);
        SpawnNature("tree_oak", new Vector3(2.9f, 0f, 2.55f), new Vector3(0f, 140f, 0f), 1.0f, props);
        SpawnPlatformer("rock_largeA", new Vector3(2.7f, 0f, 2.25f), new Vector3(0f, 35f, 0f), 1.35f, props);
        SpawnNature("rock_smallA", new Vector3(-2.7f, 0f, 1.85f), new Vector3(0f, 80f, 0f), 1.4f, props);
        SpawnNature("rock_smallC", new Vector3(1.9f, 0f, 2.7f), new Vector3(0f, 10f, 0f), 1.2f, props);
        SpawnPlatformer("flowers", new Vector3(-1.65f, 0f, -0.85f), new Vector3(0f, 20f, 0f), 1.3f, props);
        SpawnPlatformer("flowers", new Vector3(1.55f, 0f, -1.75f), new Vector3(0f, 65f, 0f), 1.1f, props);
        SpawnNature("flower_redA", new Vector3(1.35f, 0f, 2.35f), new Vector3(0f, 0f, 0f), 1.2f, props);
        SpawnNature("flower_yellowA", new Vector3(-1.95f, 0f, 2.35f), new Vector3(0f, 50f, 0f), 1.2f, props);
        SpawnPlatformer("mushrooms", new Vector3(-2.1f, 0f, -1.35f), new Vector3(0f, 30f, 0f), 1.3f, props);
        SpawnNature("mushroom_red", new Vector3(0.95f, 0f, -2.55f), new Vector3(0f, 0f, 0f), 1.3f, props);
        SpawnPlatformer("grass", new Vector3(1.15f, 0f, 2.45f), new Vector3(0f, 40f, 0f), 1.4f, props);
        SpawnNature("grass_large", new Vector3(-0.55f, 0f, 2.75f), new Vector3(0f, 100f, 0f), 1.2f, props);
        SpawnPlatformer("crate", new Vector3(2.25f, 0f, -0.95f), new Vector3(0f, 15f, 0f), 1.3f, props);
        SpawnPlatformer("barrel", new Vector3(2.75f, 0f, -0.25f), new Vector3(0f, 0f, 0f), 1.2f, props);
        SpawnPlatformer("sign", new Vector3(0.25f, 0f, 2.55f), new Vector3(0f, 0f, 0f), 1.4f, props);

        // Gameplay preview objects
        var interact = new GameObject("Interactive Objects").transform;
        var coinPositions = new[]
        {
            new Vector3(4.55f, 1.35f, 0.35f),
            new Vector3(6.2f, 1.95f, 1.0f),
            new Vector3(7.7f, 2.55f, 1.6f),
            new Vector3(9.2f, 3.15f, 2.2f),
            new Vector3(10.7f, 3.75f, 2.8f),
        };
        for (int i = 0; i < coinPositions.Length; i++)
            SpawnPlatformer("coin-gold", "Coin " + (i + 1), coinPositions[i], new Vector3(0f, 0f, 0f), 1f, interact);

        SpawnPlatformer("spring", "Jump Pad", new Vector3(2.45f, 0f, 0.45f), new Vector3(0f, 0f, 0f), 1.35f, interact);
        SpawnPlatformer("flag", "Checkpoint Flag", new Vector3(-2.25f, 0f, 1.65f), new Vector3(0f, 25f, 0f), 1.6f, interact);

        // Goal portal
        var goal = new GameObject("Level Goal (Portal)").transform;
        goal.SetParent(interact, false);
        SpawnPlatformer("door-large-open", "Portal Arch", new Vector3(12.2f, 3.4f, 3.2f), new Vector3(0f, 180f, 0f), 2.2f, goal);
        var disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        disc.name = "Portal Energy";
        disc.transform.SetParent(goal, false);
        disc.transform.localPosition = new Vector3(12.2f, 4.55f, 3.2f);
        disc.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        disc.transform.localScale = new Vector3(0.85f, 0.01f, 1.4f);
        UnityEngine.Object.DestroyImmediate(disc.GetComponent<Collider>());
        var discRenderer = disc.GetComponent<Renderer>();
        discRenderer.sharedMaterial = portalMat;
        var point = new GameObject("Portal Light").AddComponent<Light>();
        point.transform.SetParent(goal, false);
        point.transform.localPosition = new Vector3(12.2f, 4.6f, 2.5f);
        point.type = LightType.Point;
        point.color = new Color(0.35f, 0.9f, 1f);
        point.range = 9f;
        point.intensity = 3.5f;
        SpawnPlatformer("star", "Portal Star", new Vector3(12.2f, 5.95f, 3.2f), new Vector3(0f, 0f, 0f), 1.6f, goal);

        // Player preview
        var playerRoot = new GameObject("Player (Preview)");
        var model = Spawn(PlayerModel, "character-medium", new Vector3(0f, 0.09f, 0f), new Vector3(0f, 180f, 0f), 0.45f, playerRoot.transform);
        if (model != null)
        {
            foreach (var smr in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                smr.sharedMaterial = playerMat;
            var rootBone = model.transform.Find("Root");
            if (rootBone != null)
            {
                var anim = rootBone.GetComponent<Animator>();
                if (anim == null) anim = rootBone.gameObject.AddComponent<Animator>();
                anim.runtimeAnimatorController = ctrl;
                anim.applyRootMotion = false;
            }
        }

        // UI mock-up (shows imported Kenney UI assets)
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Font.CreateDynamicFontFromOSFont("Segoe UI", 32);

        var canvasGo = new GameObject("UI Preview (Kenney)",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        var panel = new GameObject("HUD Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasGo.transform, false);
        var prt = panel.GetComponent<RectTransform>();
        prt.anchorMin = prt.anchorMax = new Vector2(0f, 1f);
        prt.pivot = new Vector2(0f, 1f);
        prt.anchoredPosition = new Vector2(38f, -38f);
        prt.sizeDelta = new Vector2(430f, 108f);
        var pimg = panel.GetComponent<Image>();
        pimg.sprite = LoadSprite(Art + "/UI/KenneyUI/button_rectangle_depth_gradient.png");
        pimg.color = new Color(0.10f, 0.30f, 0.54f, 0.96f);

        var icon = new GameObject("Coin Icon", typeof(RectTransform), typeof(Image));
        icon.transform.SetParent(panel.transform, false);
        var irt = icon.GetComponent<RectTransform>();
        irt.anchorMin = irt.anchorMax = new Vector2(0f, 1f);
        irt.pivot = new Vector2(0f, 1f);
        irt.anchoredPosition = new Vector2(18f, -18f);
        irt.sizeDelta = new Vector2(70f, 70f);
        var iimg = icon.GetComponent<Image>();
        iimg.sprite = LoadSprite(Art + "/UI/KenneyIcons/star.png");
        iimg.color = new Color(1f, 0.85f, 0.2f, 1f);

        var textGo = new GameObject("HUD Text", typeof(RectTransform), typeof(Text));
        textGo.transform.SetParent(panel.transform, false);
        var trt = textGo.GetComponent<RectTransform>();
        trt.anchorMin = trt.anchorMax = new Vector2(0f, 1f);
        trt.pivot = new Vector2(0f, 1f);
        trt.anchoredPosition = new Vector2(105f, -20f);
        trt.sizeDelta = new Vector2(310f, 68f);
        var txt = textGo.GetComponent<Text>();
        txt.font = font;
        txt.fontSize = 38;
        txt.fontStyle = FontStyle.Bold;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleLeft;
        txt.text = "COINS  0 / 5";

        var title = new GameObject("Title", typeof(RectTransform), typeof(Text));
        title.transform.SetParent(canvasGo.transform, false);
        var trt2 = title.GetComponent<RectTransform>();
        trt2.anchorMin = trt2.anchorMax = new Vector2(0.5f, 1f);
        trt2.pivot = new Vector2(0.5f, 1f);
        trt2.anchoredPosition = new Vector2(0f, -36f);
        trt2.sizeDelta = new Vector2(900f, 64f);
        var ttxt = title.GetComponent<Text>();
        ttxt.font = font;
        ttxt.fontSize = 42;
        ttxt.fontStyle = FontStyle.Bold;
        ttxt.color = Color.white;
        ttxt.alignment = TextAnchor.MiddleCenter;
        ttxt.text = "PHASE 1  -  ASSET PREVIEW";

        EditorSceneManager.MarkSceneDirty(scene);
        var scenePath = "Assets/Scenes/AssetPreview.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        Selection.activeGameObject = playerRoot;
        SceneView.lastActiveSceneView?.FrameSelected();
    }
}
