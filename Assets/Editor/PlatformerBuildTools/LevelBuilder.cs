using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace StylizedPlatformer.EditorTools
{
    /// <summary>
    /// Procedurally authors every gameplay level plus the menu and victory scenes.
    /// Layouts are deterministic, themed and built from the shared prefab library.
    /// </summary>
    public static class LevelBuilder
    {
        // ---------------------------------------------------------------- themes

        class Theme
        {
            public string id;
            public Color tint = Color.white;
            public Color rockTint = Color.white;
            public Color skyTint, groundTint;
            public float atmosphere = 0.8f, exposure = 1.35f;
            public Color fogColor;
            public float fogStart = 90f, fogEnd = 520f;
            public Color sunColor;
            public float sunIntensity = 1.4f;
            public Vector3 sunEuler = new Vector3(46f, -32f, 0f);
            public Color ambientSky, ambientEquator, ambientGround;
            public float ambientIntensity = 1f;
            public AmbientTheme ambientFx = AmbientTheme.Dust;
            public Material mountain;
            public float bloom = 0.55f, vignette = 0.26f, saturation = 8f, contrast = 6f, temperature = 0f;
            public Color crystal = new Color(0.45f, 0.9f, 1f);
            public bool lanterns;
            public bool stonePlatforms;
        }

        static Theme Meadow()
        {
            return new Theme
            {
                id = "meadow",
                tint = Color.white,
                rockTint = new Color(0.75f, 0.78f, 0.72f),
                skyTint = new Color(0.42f, 0.7f, 0.98f),
                groundTint = new Color(0.6f, 0.72f, 0.76f),
                atmosphere = 0.66f,
                fogColor = new Color(0.7f, 0.84f, 0.96f),
                fogStart = 120f,
                fogEnd = 660f,
                sunColor = new Color(1f, 0.95f, 0.82f),
                sunIntensity = 1.45f,
                sunEuler = new Vector3(48f, -38f, 0f),
                ambientSky = new Color(0.5f, 0.68f, 0.9f),
                ambientEquator = new Color(0.55f, 0.62f, 0.52f),
                ambientGround = new Color(0.3f, 0.36f, 0.29f),
                ambientFx = AmbientTheme.Dust,
                mountain = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Mountain_Meadow.mat"),
                bloom = 0.5f,
                saturation = 10f
            };
        }

        static Theme Sunset()
        {
            return new Theme
            {
                id = "sunset",
                tint = new Color(1f, 0.8f, 0.68f),
                rockTint = new Color(0.82f, 0.6f, 0.5f),
                skyTint = new Color(0.98f, 0.56f, 0.34f),
                groundTint = new Color(0.48f, 0.27f, 0.3f),
                atmosphere = 1.35f,
                exposure = 1.45f,
                fogColor = new Color(0.93f, 0.62f, 0.45f),
                fogStart = 85f,
                fogEnd = 520f,
                sunColor = new Color(1f, 0.66f, 0.42f),
                sunIntensity = 1.6f,
                sunEuler = new Vector3(16f, -58f, 0f),
                ambientSky = new Color(0.72f, 0.46f, 0.38f),
                ambientEquator = new Color(0.58f, 0.38f, 0.32f),
                ambientGround = new Color(0.3f, 0.2f, 0.2f),
                ambientFx = AmbientTheme.Embers,
                mountain = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Mountain_Sunset.mat"),
                bloom = 0.8f,
                vignette = 0.3f,
                saturation = 12f,
                contrast = 8f,
                temperature = 12f,
                stonePlatforms = true
            };
        }

        static Theme Frost()
        {
            return new Theme
            {
                id = "frost",
                tint = new Color(0.84f, 0.94f, 1f),
                rockTint = new Color(0.68f, 0.8f, 0.92f),
                skyTint = new Color(0.6f, 0.79f, 0.97f),
                groundTint = new Color(0.74f, 0.83f, 0.93f),
                atmosphere = 0.58f,
                exposure = 1.28f,
                fogColor = new Color(0.79f, 0.88f, 0.98f),
                fogStart = 75f,
                fogEnd = 460f,
                sunColor = new Color(0.92f, 0.96f, 1f),
                sunIntensity = 1.2f,
                sunEuler = new Vector3(34f, 148f, 0f),
                ambientSky = new Color(0.58f, 0.74f, 0.92f),
                ambientEquator = new Color(0.6f, 0.72f, 0.84f),
                ambientGround = new Color(0.38f, 0.47f, 0.58f),
                ambientFx = AmbientTheme.Snow,
                mountain = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Mountain_Frost.mat"),
                bloom = 0.6f,
                vignette = 0.24f,
                saturation = 4f,
                contrast = 7f,
                temperature = -14f,
                crystal = new Color(0.55f, 0.92f, 1f)
            };
        }

        static Theme Night()
        {
            return new Theme
            {
                id = "night",
                tint = new Color(0.5f, 0.62f, 0.9f),
                rockTint = new Color(0.36f, 0.44f, 0.66f),
                skyTint = new Color(0.07f, 0.11f, 0.26f),
                groundTint = new Color(0.03f, 0.05f, 0.1f),
                atmosphere = 0.45f,
                exposure = 0.95f,
                fogColor = new Color(0.09f, 0.14f, 0.28f),
                fogStart = 65f,
                fogEnd = 380f,
                sunColor = new Color(0.62f, 0.76f, 1f),
                sunIntensity = 0.62f,
                sunEuler = new Vector3(38f, 122f, 0f),
                ambientSky = new Color(0.16f, 0.22f, 0.42f),
                ambientEquator = new Color(0.13f, 0.19f, 0.34f),
                ambientGround = new Color(0.05f, 0.07f, 0.13f),
                ambientFx = AmbientTheme.Stars,
                mountain = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Mountain_Night.mat"),
                bloom = 1.15f,
                vignette = 0.34f,
                saturation = 12f,
                contrast = 10f,
                temperature = -18f,
                crystal = new Color(0.45f, 0.95f, 1f),
                lanterns = true,
                stonePlatforms = true
            };
        }

        static Theme ThemeFor(int level)
        {
            if (level <= 3) return Meadow();
            if (level <= 6) return Sunset();
            if (level <= 8) return Frost();
            return Night();
        }

        // ---------------------------------------------------------------- public entry points

        public static string BuildLevel01() => BuildLevel(1);

        public static string BuildLevels02to10()
        {
            for (int i = 2; i <= 10; i++) BuildLevel(i);
            return "Levels 02-10 built";
        }

        public static string BuildMenuScenes()
        {
            BuildHeroScene("MainMenu", true);
            BuildHeroScene("GameOverWin", false);
            return "Menu scenes built";
        }

        public static string RegisterScenes()
        {
            var list = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true)
            };
            for (int i = 1; i <= 10; i++)
                list.Add(new EditorBuildSettingsScene(ScenePath(i), true));
            list.Add(new EditorBuildSettingsScene("Assets/Scenes/GameOverWin.unity", true));
            EditorBuildSettings.scenes = list.ToArray();
            return "Build settings: " + list.Count + " scenes";
        }

        // ---------------------------------------------------------------- scene scaffolding

        static string ScenePath(int level) => "Assets/Scenes/Level" + level.ToString("00") + ".unity";

        static string BuildLevel(int level)
        {
            var theme = ThemeFor(level);
            var rng = new System.Random(level * 7919 + 101);
            B.EnsureFolder("Assets/Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Light sun = BuildSun(theme);
            ApplyEnvironment(theme, sun);
            BuildPostProfile(theme, "L" + level.ToString("00"));
            BuildSea(theme, new Vector3(0f, 0f, 70f));

            var root = new GameObject("Level").transform;

            Vector3 spawn = Vector3.zero;
            Vector3 end = Vector3.zero;
            Vector3 levelCenter = Vector3.zero;
            BuildRoute(level, theme, rng, root, out spawn, out end, out levelCenter);

            BuildBackground(theme, rng, root, levelCenter);
            BuildKillZone(root, levelCenter);

            var player = BuildPlayer(spawn);
            BuildCamera(player.transform, theme);
            BuildBootstrap(level, spawn);

            var ambient = new GameObject("Ambient FX");
            ambient.transform.SetParent(Camera.main != null ? Camera.main.transform : root, false);
            ambient.AddComponent<AmbientParticles>().theme = theme.ambientFx;

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath(level));
            AssetDatabase.SaveAssets();
            return "Built Level" + level.ToString("00");
        }

        static Light BuildSun(Theme theme)
        {
            var go = new GameObject("Sun");
            go.transform.rotation = Quaternion.Euler(theme.sunEuler);
            go.transform.position = new Vector3(0f, 60f, 0f);
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = theme.sunColor;
            light.intensity = theme.sunIntensity;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.82f;
            light.shadowBias = 0.04f;
            light.shadowNormalBias = 0.35f;
            RenderSettings.sun = light;
            return light;
        }

        static void ApplyEnvironment(Theme theme, Light sun)
        {
            RenderSettings.skybox = SkyMaterial(theme);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = theme.ambientSky;
            RenderSettings.ambientEquatorColor = theme.ambientEquator;
            RenderSettings.ambientGroundColor = theme.ambientGround;
            RenderSettings.ambientIntensity = theme.ambientIntensity;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = theme.fogColor;
            RenderSettings.fogStartDistance = theme.fogStart;
            RenderSettings.fogEndDistance = theme.fogEnd;
            DynamicGI.UpdateEnvironment();
        }

        static Material SkyMaterial(Theme theme)
        {
            string path = B.Materials + "/M_Sky_" + theme.id + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            var shader = Shader.Find("Skybox/Procedural");
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.shader = shader;
            mat.SetColor("_SkyTint", theme.skyTint);
            mat.SetColor("_GroundColor", theme.groundTint);
            mat.SetFloat("_AtmosphereThickness", theme.atmosphere);
            mat.SetFloat("_Exposure", theme.exposure);
            mat.SetFloat("_SunSize", 0.045f);
            mat.SetFloat("_SunSizeConvergence", 5f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static void BuildPostProfile(Theme theme, string key)
        {
            string path = B.Materials + "/Post_" + theme.id + "_" + key + ".asset";
            AssetDatabase.DeleteAsset(path);
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);

            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);

            var bloom = profile.Add<Bloom>(true);
            bloom.intensity.Override(theme.bloom);
            bloom.threshold.Override(0.85f);
            bloom.scatter.Override(0.72f);
            bloom.highQualityFiltering.Override(true);

            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(theme.vignette);
            vignette.smoothness.Override(0.45f);
            vignette.color.Override(new Color(0.01f, 0.02f, 0.05f));

            var color = profile.Add<ColorAdjustments>(true);
            color.saturation.Override(theme.saturation);
            color.contrast.Override(theme.contrast);
            color.postExposure.Override(theme.id == "night" ? 0.2f : 0.05f);

            var white = profile.Add<WhiteBalance>(true);
            white.temperature.Override(theme.temperature);
            white.tint.Override(theme.id == "sunset" ? 6f : 0f);

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();

            var go = new GameObject("Global Volume");
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 1f;
            volume.profile = profile;
        }

        static void BuildSea(Theme theme, Vector3 center)
        {
            var waterMat = B.Tinted(AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Water.mat"),
                theme.id == "night" ? new Color(0.24f, 0.4f, 0.72f) : new Color(0.66f, 0.9f, 1f), theme.id);
            var sea = B.Primitive(PrimitiveType.Cube, "Sea", null,
                new Vector3(center.x, -34f, center.z), new Vector3(1400f, 0.5f, 1400f), waterMat, false);
            sea.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            sea.GetComponent<Renderer>().receiveShadows = false;
        }

        static void BuildKillZone(Transform root, Vector3 center)
        {
            var go = new GameObject("Kill Zone");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(center.x, -60f, center.z);
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(700f, 6f, 700f);
            go.AddComponent<KillZone>();
        }

        // ---------------------------------------------------------------- player + camera

        static GameObject BuildPlayer(Vector3 spawn)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player.prefab");
            var player = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            player.transform.position = spawn;
            player.transform.rotation = Quaternion.identity;
            return player;
        }

        static Camera BuildCamera(Transform target, Theme theme, bool orbit = false, Vector3? pivot = null)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            var cam = go.AddComponent<Camera>();
            go.AddComponent<AudioListener>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.fieldOfView = 58f;
            cam.nearClipPlane = 0.08f;
            cam.farClipPlane = 1000f;

            var data = go.GetComponent<UniversalAdditionalCameraData>();
            if (data == null) data = go.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.antialiasingQuality = AntialiasingQuality.High;

            if (orbit)
            {
                var orbitComp = go.AddComponent<MenuCameraOrbit>();
                if (pivot.HasValue) orbitComp.pivot = pivot.Value;
                go.transform.position = orbitComp.pivot + new Vector3(-15f, 10f, -12f);
                go.transform.LookAt(orbitComp.pivot);
            }
            else
            {
                var follow = go.AddComponent<ThirdPersonCamera>();
                follow.target = target;
                follow.pivotHeight = 1.5f;
                follow.distance = 6.4f;
                follow.baseFov = 58f;
                follow.sprintFov = 67f;
                follow.collisionMask = ~(1 << LayerMask.NameToLayer("Player"));
                if (target != null)
                {
                    go.transform.position = target.position + new Vector3(0f, 3.6f, -6.4f);
                    go.transform.LookAt(target.position + Vector3.up * 1.5f);
                }
            }
            return cam;
        }

        static void BuildBootstrap(int level, Vector3 spawn)
        {
            var go = new GameObject("Scene Bootstrap");
            var boot = go.AddComponent<SceneBootstrap>();
            var so = new SerializedObject(boot);
            so.FindProperty("levelNumber").intValue = level;
            so.FindProperty("levelTitle").stringValue = GameManager.LevelTitles[level - 1];
            so.FindProperty("spawnPoint").vector3Value = spawn;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------------------------------------------------------------- route generation

        class Island
        {
            public Vector3 center;
            public Vector2 size;
            public float height;
            public Transform root;
            public int index;
        }

        static void BuildRoute(int level, Theme theme, System.Random rng, Transform root,
            out Vector3 spawn, out Vector3 endCenter, out Vector3 levelCenter)
        {
            int count = 11 + level; // 12 .. 21 islands
            float difficulty = Mathf.InverseLerp(1f, 10f, level);
            float baseGap = Mathf.Lerp(1.7f, 3.1f, difficulty);
            float gapJitter = Mathf.Lerp(0.8f, 1.5f, difficulty);
            float baseSize = Mathf.Lerp(4.6f, 3.5f, difficulty);
            float sizeJitter = Mathf.Lerp(1.0f, 0.6f, difficulty);
            int checkpointA = Mathf.RoundToInt(count * 0.36f);
            int checkpointB = Mathf.RoundToInt(count * 0.71f);

            var islands = new List<Island>();
            Vector3 center = new Vector3(0f, 0f, 0f);
            float heading = 0f;
            spawn = new Vector3(0f, 0.1f, 0f);
            endCenter = Vector3.zero;

            for (int i = 0; i < count; i++)
            {
                bool first = i == 0;
                bool last = i == count - 1;
                Vector2 size;
                if (first) size = new Vector2(7f, 7f);
                else if (last) size = new Vector2(8f, 8f);
                else
                {
                    float w = baseSize + R(rng, -sizeJitter, sizeJitter);
                    float d = baseSize + R(rng, -sizeJitter, sizeJitter);
                    size = new Vector2(Mathf.Clamp(w, 3.1f, 6.4f), Mathf.Clamp(d, 3.1f, 6.4f));
                }

                float top = center.y;
                if (last) top = center.y;

                var island = CreateIsland(theme, root, center, size, first ? 2.2f : 1.4f, i);
                islands.Add(island);

                if (first)
                {
                    spawn = island.center + Vector3.up * 0.05f;
                    BuildSpawnPad(theme, island);
                }

                if (!first && !last)
                {
                    bool isCheckpoint = i == checkpointA || i == checkpointB;
                    bool plannedRise = (i == 3 || i == Mathf.RoundToInt(count * 0.55f)) && level >= 2;
                    if (isCheckpoint)
                    {
                        BuildCheckpoint(island, theme);
                    }
                    else if (!plannedRise)
                    {
                        float hazardChance = Mathf.Lerp(0.42f, 0.78f, difficulty);
                        if (R(rng, 0f, 1f) < hazardChance)
                            PlaceHazard(level, theme, rng, island, root, islands.Count > 1 ? Direction(islands[i - 1].center, island.center) : Vector3.forward);
                    }

                    DecorateIsland(theme, rng, island);
                }
                else
                {
                    DecorateIsland(theme, rng, island);
                }

                // coins resting on the island
                if (!first && !last && R(rng, 0f, 1f) < 0.55f)
                {
                    Vector3 right = Vector3.Cross(Vector3.up, Direction(center, center + Vector3.forward)).normalized;
                    int coinCount = R(rng, 0f, 1f) < 0.4f ? 3 : 2;
                    for (int c = 0; c < coinCount; c++)
                    {
                        float offset = (c - (coinCount - 1) * 0.5f) * 0.85f;
                        Vector3 p = island.center + right * offset + Vector3.up * 0.95f;
                        PlaceCoin(root, p, false);
                    }
                }

                if (last)
                {
                    endCenter = center;
                    Vector3 approach = islands.Count > 1 ? Direction(islands[islands.Count - 2].center, center) : Vector3.forward;
                    BuildGoal(island, root, center, approach);
                    break;
                }

                // ---- choose link type and place the next island
                bool checkpointNext = i + 1 == checkpointA || i + 1 == checkpointB;
                bool moving = level >= 2 && i > 2 && i < count - 3 && !checkpointNext && R(rng, 0f, 1f) < 0.18f + difficulty * 0.08f;
                bool crumbling = !moving && level >= 3 && i > 2 && i < count - 3 && !checkpointNext && R(rng, 0f, 1f) < 0.12f;

                float turn = R(rng, -1f, 1f) * Mathf.Lerp(10f, 26f, difficulty);
                heading = Mathf.Clamp(heading + turn, -42f, 42f);
                Vector3 dir = Quaternion.Euler(0f, heading, 0f) * Vector3.forward;
                Vector3 rightDir = Quaternion.Euler(0f, heading, 0f) * Vector3.right;

                float halfA = Mathf.Max(size.x, size.y) * 0.5f;
                float nextWidth = baseSize + R(rng, -sizeJitter, sizeJitter);
                float nextDepth = baseSize + R(rng, -sizeJitter, sizeJitter);
                Vector2 nextSize = new Vector2(Mathf.Clamp(nextWidth, 3.1f, 6.4f), Mathf.Clamp(nextDepth, 3.1f, 6.4f));
                if (i + 1 == count - 1) nextSize = new Vector2(8f, 8f);
                float halfB = Mathf.Max(nextSize.x, nextSize.y) * 0.5f;

                float edgeGap = moving ? R(rng, 5.8f, 7.2f)
                    : crumbling ? R(rng, 6.5f, 8.0f)
                    : baseGap + R(rng, 0f, gapJitter);
                float rise = R(rng, -0.45f, 0.75f);
                if ((i == 3 || i == Mathf.RoundToInt(count * 0.55f)) && level >= 2)
                    rise = R(rng, 2.1f, 2.6f);
                if (i == count - 3) rise = 0f;

                Vector3 nextCenter = center + dir * (halfA + edgeGap + halfB);
                nextCenter.y = center.y + rise;

                // coins arcing across the gap
                if (!moving && !crumbling && R(rng, 0f, 1f) < 0.62f)
                {
                    int n = R(rng, 0f, 1f) < 0.45f ? 3 : 2;
                    for (int c = 0; c < n; c++)
                    {
                        float f = (c + 1f) / (n + 1f);
                        Vector3 p = Vector3.Lerp(center, nextCenter, f);
                        p.y += 1.3f + Mathf.Sin(f * Mathf.PI) * 1.15f;
                        PlaceCoin(root, p, false);
                    }
                }

                if (moving)
                {
                    BuildMovingPlatform(root, island, nextCenter, dir, level, halfB);
                }
                else if (crumbling)
                {
                    BuildCrumblingGap(theme, root, island, nextCenter, level);
                }
                else if (rise > 1.6f && !checkpointNext)
                {
                    BuildJumpPad(theme, root, island, dir);
                }

                center = nextCenter;
            }

            levelCenter = (islands[0].center + islands[islands.Count - 1].center) * 0.5f;

            // hidden bonus coin off the side of a mid-route island
            if (islands.Count > 6)
            {
                var secret = islands[Mathf.Clamp(islands.Count / 2 + 2, 3, islands.Count - 3)];
                Vector3 side = Vector3.Cross(Vector3.up, Direction(islands[0].center, islands[1].center)).normalized;
                Vector3 tip = secret.center + side * (secret.size.x * 0.5f + 2.1f) + Vector3.up * 1.15f;
                PlaceCoin(root, tip, true);
                var ledge = CreatePlatform(root, tip + Vector3.down * 0.12f, new Vector2(2.2f, 2.2f), 0.7f, theme, -1);
                DecorCrystal(theme, ledge.root, Vector3.zero, 1.2f);
            }
        }

        static float R(System.Random rng, float min, float max) => min + (float)rng.NextDouble() * (max - min);

        static Vector3 Direction(Vector3 from, Vector3 to)
        {
            var d = to - from;
            d.y = 0f;
            return d.sqrMagnitude > 0.001f ? d.normalized : Vector3.forward;
        }

        static Island CreateIsland(Theme theme, Transform parent, Vector3 center, Vector2 size, float height, int index)
        {
            var island = CreatePlatform(parent, center, size, height, theme, index);
            island.index = index;
            return island;
        }

        static Island CreatePlatform(Transform parent, Vector3 topCenter, Vector2 size, float height, Theme theme, int index)
        {
            var root = new GameObject("Island " + index);
            root.transform.SetParent(parent, false);
            root.transform.position = topCenter;

            var visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);

            bool stone = theme.stonePlatforms && index >= 0;
            if (stone)
            {
                int tiles = size.x > 5.2f || size.y > 5.2f ? 3 : 2;
                float tileX = size.x / tiles;
                float tileZ = size.y / tiles;
                for (int tx = 0; tx < tiles; tx++)
                {
                    for (int tz = 0; tz < tiles; tz++)
                    {
                        float x = -size.x * 0.5f + tileX * (tx + 0.5f);
                        float z = -size.y * 0.5f + tileZ * (tz + 0.5f);
                        var tile = B.InstantiateModel(B.Platformer + "/platform-fortified.fbx", visual.transform,
                            new Vector3(x, -0.21f, z), Vector3.zero, new Vector3(tileX, 1f, tileZ));
                        if (tile != null)
                        {
                            B.StripColliders(tile);
                            B.ApplyTheme(tile, theme.tint, theme.id);
                        }
                    }
                }
            }
            else
            {
                var block = B.InstantiateModel(B.Platformer + "/block-grass-large.fbx", visual.transform,
                    new Vector3(0f, -height, 0f), Vector3.zero,
                    new Vector3(size.x / 2.08f, height, size.y / 2.08f));
                if (block != null)
                {
                    B.StripColliders(block);
                    B.ApplyTheme(block, theme.tint, theme.id);
                }
            }

            // floating rock underside
            var rockMat = B.Tinted(AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Stone.mat"), theme.rockTint, theme.id);
            var under = B.Primitive(PrimitiveType.Cube, "Island Rock", visual.transform,
                new Vector3(0f, -height - 1.15f, 0f),
                new Vector3(size.x * 0.86f, 2.3f, size.y * 0.86f), rockMat, false);
            var under2 = B.Primitive(PrimitiveType.Cube, "Island Tip", visual.transform,
                new Vector3(0f, -height - 3.0f, 0f),
                new Vector3(size.x * 0.52f, 2.1f, size.y * 0.52f), rockMat, false);
            under.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.On;
            under2.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.On;

            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, -height * 0.5f, 0f);
            col.size = new Vector3(size.x, height, size.y);
            root.layer = LayerMask.NameToLayer("Ground");

            if (stone)
            {
                // thin glowing rim so sharp stone edges read at night
                var glowMat = B.Tinted(AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_PortalEnergy.mat"), theme.id == "night" ? new Color(0.4f, 0.8f, 1f) : theme.tint, theme.id + "Glow");
                var rim = B.Primitive(PrimitiveType.Cube, "Rim", visual.transform,
                    new Vector3(0f, -0.24f, 0f), new Vector3(size.x * 1.005f, 0.05f, size.y * 1.005f), glowMat, false);
                rim.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                rim.transform.localScale = new Vector3(size.x * 1.01f, 0.04f, size.y * 1.01f);
                rim.transform.localPosition = new Vector3(0f, -0.215f, 0f);
            }

            return new Island { center = topCenter, size = size, height = height, root = root.transform, index = index };
        }

        static void BuildSpawnPad(Theme theme, Island island)
        {
            Color ringColor = theme.id == "night" || theme.id == "frost"
                ? theme.crystal
                : new Color(1f, 0.84f, 0.42f);
            var ringMat = B.Tinted(AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_PortalEnergy.mat"),
                ringColor, theme.id + "Spawn");

            const int tiles = 20;
            const float radius = 1.25f;
            for (int i = 0; i < tiles; i++)
            {
                float angle = i * Mathf.PI * 2f / tiles;
                var tile = B.Primitive(PrimitiveType.Cube, "Spawn Marker",
                    island.root, Vector3.zero, new Vector3(0.34f, 0.03f, 0.12f), ringMat, false);
                tile.transform.localPosition = new Vector3(Mathf.Cos(angle) * radius, 0.035f, Mathf.Sin(angle) * radius);
                tile.transform.localRotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg + 90f, 0f);
                tile.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                tile.GetComponent<Renderer>().receiveShadows = false;
            }
        }

        static void BuildCheckpoint(Island island, Theme theme)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
            var cp = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            cp.transform.SetParent(island.root, false);
            cp.transform.position = island.center + Vector3.up * 0.02f;
            cp.transform.rotation = Quaternion.identity;
        }

        static void BuildGoal(Island island, Transform root, Vector3 center, Vector3 approach)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/LevelGoal.prefab");
            var goal = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            goal.transform.SetParent(root, true);
            goal.transform.position = center + Vector3.up * 0.02f;
            goal.transform.rotation = Quaternion.LookRotation(-approach, Vector3.up);

            for (int i = 0; i < 5; i++)
            {
                float f = (i + 1f) / 6f;
                Vector3 p = center - approach * Mathf.Lerp(4.2f, 1.1f, f);
                PlaceCoin(root, p + Vector3.up * (1.2f + Mathf.Sin(f * Mathf.PI) * 0.5f), false);
            }
        }

        // ---------------------------------------------------------------- hazards + platforms

        static void PlaceHazard(int level, Theme theme, System.Random rng, Island island, Transform root, Vector3 dir)
        {
            var rot = Quaternion.LookRotation(dir, Vector3.up);
            float w = island.size.x;
            float d = island.size.y;
            float roll = R(rng, 0f, 1f);

            if (w >= 4f && roll < 0.32f)
            {
                var go = Spawn("Assets/Prefabs/Obstacles/LowBarrier.prefab", island.center, rot);
                go.transform.SetParent(root, true);
            }
            else if (w >= 5.2f && d >= 4.6f && roll < 0.5f)
            {
                var go = Spawn("Assets/Prefabs/Obstacles/SpinningSweeper.prefab", island.center, rot);
                go.transform.SetParent(root, true);
                var spin = go.GetComponent<SpinningSweeper>();
                spin.degreesPerSecond = 58f + level * 6f;
            }
            else if (w >= 5.6f && d >= 5.0f && roll < 0.68f)
            {
                var go = Spawn("Assets/Prefabs/Obstacles/PendulumHammer.prefab", island.center, rot);
                go.transform.SetParent(root, true);
                var pend = go.GetComponentInChildren<PendulumHammer>();
                pend.period = Mathf.Max(1.5f, 2.9f - level * 0.09f);
                pend.amplitude = 44f + level * 1.4f;
            }
            else if (w >= 4.4f && roll < 0.78f)
            {
                Vector3 right = rot * Vector3.right;
                var go = Spawn("Assets/Prefabs/Obstacles/MovingSaw.prefab", island.center, rot);
                go.transform.SetParent(root, true);
                var saw = go.GetComponent<MovingSaw>();
                float reach = Mathf.Min((w * 0.5f) - 0.2f, 3.2f);
                saw.offsets = new[] { right * -reach, right * reach };
                saw.speed = Mathf.Max(1.6f, 2.9f - level * 0.1f);
            }
            else if (w >= 4.2f && roll < 0.9f)
            {
                var go = Spawn("Assets/Prefabs/Obstacles/RotatingBlade.prefab",
                    island.center + rot * Vector3.right * (w * 0.5f - 0.9f), rot);
                go.transform.SetParent(root, true);
                var blade = go.GetComponentInChildren<RotatingBlade>();
                blade.degreesPerSecond = 220f + level * 18f;
                blade.localAxis = Vector3.forward;
            }
            else
            {
                var go = Spawn("Assets/Prefabs/Obstacles/PopupSpikes.prefab", island.center, rot);
                go.transform.SetParent(root, true);
                var spike = go.GetComponent<PopupSpike>();
                spike.offset = R(rng, 0f, 2f);
                spike.downTime = Mathf.Max(0.8f, 1.6f - level * 0.06f);
            }
        }

        static GameObject Spawn(string prefabPath, Vector3 position, Quaternion rotation)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogWarning("Missing prefab " + prefabPath);
                return new GameObject("Missing");
            }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.transform.position = position;
            go.transform.rotation = rotation;
            return go;
        }

        static void BuildJumpPad(Theme theme, Transform root, Island from, Vector3 dir)
        {
            Vector3 pos = from.center + dir * (Mathf.Min(from.size.y, from.size.x) * 0.5f - 1.35f) + Vector3.up * 0.02f;
            var go = Spawn("Assets/Prefabs/JumpPad.prefab", pos, Quaternion.LookRotation(dir));
            go.transform.SetParent(root, true);
        }

        static void BuildMovingPlatform(Transform root, Island from, Vector3 to, Vector3 dir, int level, float halfB)
        {
            float halfA = Mathf.Max(from.size.x, from.size.y) * 0.5f;
            Vector3 start = from.center + dir * (halfA + 1.45f);
            start.y += 0.05f;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/MovingPlatform.prefab");
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.transform.SetParent(root, true);
            go.transform.position = start;
            var mp = go.GetComponent<MovingPlatform>();
            Vector3 far = to - dir * (halfB + 1.85f);
            far.y = start.y;
            mp.offsets = new[] { Vector3.zero, far - start };
            mp.travelTime = Mathf.Max(2.4f, 3.6f - level * 0.08f);
            mp.phase = 0.08f;
            PlaceCoin(root, Vector3.Lerp(start, far, 0.5f) + Vector3.up * 1.6f, false);
        }

        static void BuildCrumblingGap(Theme theme, Transform root, Island from, Vector3 to, int level)
        {
            for (int i = 1; i <= 3; i++)
            {
                float f = i / 4f;
                Vector3 p = Vector3.Lerp(from.center, to, f);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/CrumblingPlatform.prefab");
                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                go.transform.SetParent(root, true);
                go.transform.position = p;
                var cp = go.GetComponent<CrumblingPlatform>();
                cp.fallTime = Mathf.Max(0.8f, 1.3f - level * 0.04f);
                cp.respawnDelay = 2.8f;
                PlaceCoin(root, p + Vector3.up * 1.35f, false);
            }
        }

        static void PlaceCoin(Transform root, Vector3 position, bool bonus)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(bonus ? "Assets/Prefabs/BonusCoin.prefab" : "Assets/Prefabs/Coin.prefab");
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.transform.SetParent(root, true);
            go.transform.position = position;
        }

        // ---------------------------------------------------------------- decoration

        static void DecorateIsland(Theme theme, System.Random rng, Island island)
        {
            var decor = new GameObject("Decor");
            decor.transform.SetParent(island.root, false);
            float x = island.size.x * 0.5f;
            float z = island.size.y * 0.5f;

            int props = Mathf.Clamp(Mathf.RoundToInt(island.size.x * island.size.y / 12f), 2, 6);
            for (int i = 0; i < props; i++)
            {
                float px = R(rng, -x + 0.6f, x - 0.6f);
                float pz = R(rng, -z + 0.6f, z - 0.6f);
                if (Mathf.Abs(px) < 1.2f && Mathf.Abs(pz) < 1.6f) continue;
                if (new Vector2(px, pz).sqrMagnitude < 5.5f) continue;
                Vector3 pos = new Vector3(px, 0f, pz);
                float roll = R(rng, 0f, 1f);
                if (theme.id == "meadow")
                {
                    if (roll < 0.4f)
                    {
                        if (island.index != 0) DecorTree(theme, decor.transform, pos, R(rng, 0.9f, 1.5f), false);
                        else DecorFlowers(theme, decor.transform, pos);
                    }
                    else if (roll < 0.7f) DecorFlowers(theme, decor.transform, pos);
                    else if (roll < 0.85f) DecorRock(theme, decor.transform, pos, R(rng, 0.8f, 1.5f));
                    else DecorCrate(decor.transform, pos);
                }
                else if (theme.id == "sunset")
                {
                    if (roll < 0.35f) DecorPillar(theme, decor.transform, pos, R(rng, 1.4f, 2.8f));
                    else if (roll < 0.6f) DecorRock(theme, decor.transform, pos, R(rng, 1.0f, 2.0f));
                    else if (roll < 0.8f) DecorCrate(decor.transform, pos);
                    else DecorTree(theme, decor.transform, pos, R(rng, 0.9f, 1.4f), true);
                }
                else if (theme.id == "frost")
                {
                    if (roll < 0.4f) DecorTree(theme, decor.transform, pos, R(rng, 1.0f, 1.7f), true);
                    else if (roll < 0.72f) DecorCrystal(theme, decor.transform, pos, R(rng, 0.8f, 1.5f));
                    else DecorRock(theme, decor.transform, pos, R(rng, 0.9f, 1.7f));
                }
                else
                {
                    if (roll < 0.36f) DecorCrystal(theme, decor.transform, pos, R(rng, 1.0f, 2.2f));
                    else if (roll < 0.62f) DecorPillar(theme, decor.transform, pos, R(rng, 1.2f, 2.6f));
                    else if (roll < 0.82f) DecorRock(theme, decor.transform, pos, R(rng, 0.8f, 1.6f));
                    else DecorLantern(theme, decor.transform, pos);
                }
            }

            if (theme.lanterns)
            {
                for (int i = 0; i < 2; i++)
                {
                    Vector3 pos = new Vector3(i == 0 ? -x + 0.9f : x - 0.9f, 0f, (i == 0 ? -1f : 1f) * (z - 1.2f));
                    DecorLantern(theme, decor.transform, pos);
                }
            }
        }

        static void DecorTree(Theme theme, Transform parent, Vector3 pos, float scale, bool pine)
        {
            string model = pine ? B.Platformer + "/tree-pine.fbx" : B.Platformer + "/tree.fbx";
            var go = B.InstantiateModel(model, parent, pos, new Vector3(0f, R(new System.Random(((int)(pos.x * 100) ^ (int)(pos.z * 77))), 0f, 360f), 0f), Vector3.one * scale);
            if (go == null) return;
            B.StripColliders(go);
            B.ApplyTheme(go, theme.tint, theme.id);
        }

        static void DecorFlowers(Theme theme, Transform parent, Vector3 pos)
        {
            var go = B.InstantiateModel(B.Platformer + "/flowers.fbx", parent, pos, Vector3.zero, Vector3.one * 0.9f);
            if (go == null) return;
            B.StripColliders(go);
            B.ApplyTheme(go, theme.tint, theme.id);
        }

        static void DecorRock(Theme theme, Transform parent, Vector3 pos, float scale)
        {
            var go = B.InstantiateModel(B.Platformer + "/rocks.fbx", parent, pos, new Vector3(0f, 0f, 0f), Vector3.one * scale);
            if (go == null) return;
            B.StripColliders(go);
            B.ApplyTheme(go, theme.rockTint, theme.id);
        }

        static void DecorCrate(Transform parent, Vector3 pos)
        {
            var go = B.InstantiateModel(B.Platformer + "/crate.fbx", parent, pos, new Vector3(0f, 35f, 0f), Vector3.one * 1.1f);
            if (go != null) B.StripColliders(go);
        }

        static void DecorPillar(Theme theme, Transform parent, Vector3 pos, float height)
        {
            var stone = B.Tinted(AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Stone.mat"), theme.rockTint, theme.id);
            float h = height;
            var shaft = B.Primitive(PrimitiveType.Cube, "Pillar", parent, pos + new Vector3(0f, h * 0.5f, 0f),
                new Vector3(0.55f, h, 0.55f), stone, false);
            shaft.transform.localRotation = Quaternion.Euler(0f, R(new System.Random((int)(pos.x * 33 + pos.z * 91)), 0f, 360f), 0f);
            if (height > 2f)
                B.Primitive(PrimitiveType.Cube, "Pillar Cap", parent, pos + new Vector3(0f, h + 0.12f, 0f),
                    new Vector3(0.7f, 0.24f, 0.7f), stone, false);
        }

        static void DecorCrystal(Theme theme, Transform parent, Vector3 pos, float scale)
        {
            var mat = CrystalMaterial(theme);
            var shard = B.Primitive(PrimitiveType.Cube, "Crystal", parent, pos + new Vector3(0f, scale * 0.55f, 0f),
                new Vector3(0.28f * scale, 1.4f * scale, 0.28f * scale), mat, false);
            shard.transform.localRotation = Quaternion.Euler(12f, 38f, 8f);
            var shard2 = B.Primitive(PrimitiveType.Cube, "Crystal Small", parent, pos + new Vector3(0.32f * scale, scale * 0.3f, 0.1f * scale),
                new Vector3(0.18f * scale, 0.8f * scale, 0.18f * scale), mat, false);
            shard2.transform.localRotation = Quaternion.Euler(-14f, 70f, -10f);
        }

        static Material CrystalMaterial(Theme theme)
        {
            string path = B.Materials + "/M_Crystal_" + theme.id + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.shader = shader;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", new Color(theme.crystal.r, theme.crystal.g, theme.crystal.b, 0.62f));
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.9f);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0.1f);
            mat.EnableKeyword("_EMISSION");
            if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", theme.crystal * 2.2f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static void DecorLantern(Theme theme, Transform parent, Vector3 pos)
        {
            var stone = B.Tinted(AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_StoneDark.mat"), theme.rockTint, theme.id);
            B.Primitive(PrimitiveType.Cube, "Lantern Post", parent, pos + new Vector3(0f, 0.7f, 0f),
                new Vector3(0.18f, 1.4f, 0.18f), stone, false);
            var orb = B.Primitive(PrimitiveType.Sphere, "Lantern", parent, pos + new Vector3(0f, 1.55f, 0f),
                new Vector3(0.32f, 0.32f, 0.32f), CrystalMaterial(theme), false);
            orb.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            B.AddLight(orb, Vector3.zero, theme.crystal, 7f, 2.1f);
        }

        // ---------------------------------------------------------------- background scenery

        static void BuildBackground(Theme theme, System.Random rng, Transform root, Vector3 center)
        {
            var bg = new GameObject("Background");
            bg.transform.SetParent(root, false);

            BuildMountains(theme, rng, bg.transform, center);
            BuildDistantIslands(theme, rng, bg.transform, center);
            BuildClouds(theme, rng, bg.transform, center);
        }

        static void BuildMountains(Theme theme, System.Random rng, Transform parent, Vector3 center)
        {
            var baseMat = theme.mountain != null ? theme.mountain : AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Mountain_Meadow.mat");
            var tints = new[]
            {
                Color.white,
                new Color(1.08f, 1.1f, 1.14f),
                new Color(0.84f, 0.87f, 0.94f)
            };
            var mats = new Material[tints.Length];
            for (int i = 0; i < tints.Length; i++)
                mats[i] = B.Tinted(baseMat, tints[i], theme.id + "Mtn" + i);

            for (int i = 0; i < 18; i++)
            {
                float angle = i * (360f / 18f) + R(rng, -7f, 7f);
                float radius = R(rng, 290f, 470f);
                Vector3 dir = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                float height = R(rng, 55f, 125f);
                float width = R(rng, 55f, 105f);
                Vector3 pos = center + dir * radius + Vector3.down * R(rng, 26f, 44f);
                var mat = mats[i % mats.Length];
                BuildMountain(mat, parent, pos, width, height, rng, i);

                // secondary shoulder peak for a ridge silhouette
                if (i % 2 == 0)
                {
                    Vector3 side = Quaternion.Euler(0f, angle, 0f) * Vector3.right;
                    BuildMountain(mats[(i + 1) % mats.Length], parent,
                        pos + side * R(rng, 30f, 60f) + Vector3.back * R(rng, 10f, 30f),
                        width * R(rng, 0.55f, 0.75f), height * R(rng, 0.55f, 0.8f), rng, i + 100);
                }
            }
        }

        static void BuildMountain(Material mat, Transform parent, Vector3 basePos, float width, float height,
            System.Random rng, int seed)
        {
            var go = new GameObject("Mountain");
            go.transform.SetParent(parent, false);
            go.transform.position = basePos;
            go.transform.rotation = Quaternion.Euler(0f, R(rng, 0f, 360f), 0f);
            var mesh = MountainMesh(seed);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = mat;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            go.transform.localScale = new Vector3(width, height, width * R(rng, 0.72f, 1.05f));
        }

        static Mesh MountainMesh(int seed)
        {
            var rng = new System.Random(seed * 131 + 17);
            int sides = 11;
            int rings = 4;
            float[] heights = { 0f, 0.3f, 0.58f, 0.82f };
            float[] radii = { 1f, 0.72f, 0.46f, 0.22f };
            var ringVerts = new Vector3[rings, sides];
            for (int r = 0; r < rings; r++)
            {
                float twist = R(rng, 0f, 360f);
                for (int s = 0; s < sides; s++)
                {
                    float ang = twist + s * (360f / sides) + R(rng, -7f, 7f);
                    float rad = radii[r] * R(rng, 0.82f, 1.15f);
                    float y = heights[r] * R(rng, 0.94f, 1.06f);
                    ringVerts[r, s] = new Vector3(Mathf.Sin(ang * Mathf.Deg2Rad) * rad, y, Mathf.Cos(ang * Mathf.Deg2Rad) * rad);
                }
            }
            Vector3 apex = new Vector3(R(rng, -0.08f, 0.08f), 1f + R(rng, -0.02f, 0.05f), R(rng, -0.08f, 0.08f));

            var verts = new List<Vector3>();
            var tris = new List<int>();
            for (int r = 0; r < rings - 1; r++)
            {
                for (int s = 0; s < sides; s++)
                {
                    int n = (s + 1) % sides;
                    Vector3 a = ringVerts[r, s];
                    Vector3 b = ringVerts[r, n];
                    Vector3 c = ringVerts[r + 1, n];
                    Vector3 d = ringVerts[r + 1, s];
                    AddTri(verts, tris, a, b, c);
                    AddTri(verts, tris, a, c, d);
                }
            }
            for (int s = 0; s < sides; s++)
            {
                int n = (s + 1) % sides;
                AddTri(verts, tris, ringVerts[rings - 1, s], ringVerts[rings - 1, n], apex);
            }

            var mesh = new Mesh { name = "Low Poly Mountain" };
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        static void AddTri(List<Vector3> verts, List<int> tris, Vector3 a, Vector3 b, Vector3 c)
        {
            int i = verts.Count;
            verts.Add(a);
            verts.Add(b);
            verts.Add(c);
            tris.Add(i);
            tris.Add(i + 1);
            tris.Add(i + 2);
        }

        static void BuildDistantIslands(Theme theme, System.Random rng, Transform parent, Vector3 center)
        {
            var water = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Water.mat");
            int count = 12;
            for (int i = 0; i < count; i++)
            {
                float angle = i * (360f / count) + R(rng, -16f, 16f);
                float radius = R(rng, 80f, 230f);
                Vector3 dir = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                float y = R(rng, -14f, 26f);
                if (Mathf.Abs(angle) < 25f && radius < 120f) radius += 80f;
                Vector3 pos = center + dir * radius + Vector3.up * y;
                float size = R(rng, 8f, 20f);

                var island = new GameObject("Distant Island");
                island.transform.SetParent(parent, false);
                island.transform.position = pos;
                island.transform.rotation = Quaternion.Euler(0f, R(rng, 0f, 360f), 0f);

                var rock = B.Tinted(AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Stone.mat"), theme.rockTint, theme.id);
                var block = B.InstantiateModel(B.Platformer + "/block-grass-large.fbx", island.transform,
                    new Vector3(0f, -size * 0.45f, 0f), Vector3.zero,
                    new Vector3(size / 2.08f, size * 0.45f, size / 2.08f));
                if (block != null)
                {
                    B.StripColliders(block);
                    B.ApplyTheme(block, theme.tint, theme.id);
                }

                float baseY = -size * 0.45f;
                float[] widths = { 0.78f, 0.54f, 0.3f };
                float[] heights = { 0.52f, 0.44f, 0.34f };
                for (int b = 0; b < widths.Length; b++)
                {
                    float h = size * heights[b];
                    var chunk = B.Primitive(PrimitiveType.Cube, "Base " + b, island.transform,
                        new Vector3(R(rng, -size * 0.04f, size * 0.04f), baseY - h * 0.5f, R(rng, -size * 0.04f, size * 0.04f)),
                        new Vector3(size * widths[b], h, size * widths[b]), rock, false);
                    chunk.transform.localRotation = Quaternion.Euler(R(rng, -5f, 5f), R(rng, 0f, 90f), R(rng, -5f, 5f));
                    chunk.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                    baseY -= h;
                }

                int trees = Mathf.Clamp(Mathf.RoundToInt(size / 7f), 0, 3);
                for (int t = 0; t < trees; t++)
                {
                    var tree = B.InstantiateModel(B.Platformer + "/tree.fbx", island.transform,
                        new Vector3(R(rng, -size * 0.3f, size * 0.3f), 0f, R(rng, -size * 0.3f, size * 0.3f)),
                        new Vector3(0f, R(rng, 0f, 360f), 0f), Vector3.one * R(rng, 1.5f, 2.6f));
                    if (tree != null)
                    {
                        B.StripColliders(tree);
                        B.ApplyTheme(tree, theme.tint, theme.id);
                    }
                }

                if (i % 4 == 0 && size > 12f)
                {
                    float fx = R(rng, -size * 0.3f, size * 0.3f);
                    float fz = size * 0.42f;
                    var fall = B.Primitive(PrimitiveType.Cube, "Waterfall", island.transform,
                        new Vector3(fx, -size * 0.9f - 12f, fz),
                        new Vector3(size * 0.16f, size * 1.8f + 26f, 0.35f), water, false);
                    fall.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                    var mist = B.Primitive(PrimitiveType.Sphere, "Mist", island.transform,
                        new Vector3(fx, -size * 0.9f - 24f, fz),
                        new Vector3(size * 0.6f, size * 0.16f, size * 0.6f),
                        AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Cloud.mat"), false);
                    mist.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                }

                if (i % 3 == 1)
                {
                    island.AddComponent<SlowRotate>().bobAmplitude = R(rng, 0.2f, 0.8f);
                }
            }
        }

        static void BuildClouds(Theme theme, System.Random rng, Transform parent, Vector3 center)
        {
            var cloudMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Cloud.mat");
            int count = 14;
            for (int i = 0; i < count; i++)
            {
                float angle = R(rng, 0f, 360f);
                float radius = R(rng, 55f, 260f);
                float y = R(rng, 28f, 78f);
                Vector3 dir = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                BuildCloud(cloudMat, parent, center + dir * radius + Vector3.up * y, R(rng, 4f, 11f), rng);
            }
        }

        static void BuildCloud(Material mat, Transform parent, Vector3 pos, float scale, System.Random rng)
        {
            var root = new GameObject("Cloud");
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            int puffs = 4 + (int)(R(rng, 0f, 3f));
            for (int i = 0; i < puffs; i++)
            {
                var puff = B.Primitive(PrimitiveType.Sphere, "Puff", root.transform,
                    new Vector3(R(rng, -scale * 0.6f, scale * 0.6f), R(rng, -scale * 0.08f, scale * 0.12f), R(rng, -scale * 0.3f, scale * 0.3f)),
                    new Vector3(scale * R(rng, 0.7f, 1.25f), scale * R(rng, 0.28f, 0.5f), scale * R(rng, 0.6f, 1f)), mat, false);
                var renderer = puff.GetComponent<Renderer>();
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
        }

        // ---------------------------------------------------------------- menu / victory scene

        static void BuildHeroScene(string sceneName, bool menu)
        {
            var theme = menu ? Meadow() : Sunset();
            theme.stonePlatforms = false;
            var rng = new System.Random(menu ? 4242 : 9191);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Light sun = BuildSun(theme);
            ApplyEnvironment(theme, sun);
            BuildPostProfile(theme, sceneName);
            BuildSea(theme, new Vector3(0f, 0f, 10f));

            var root = new GameObject("Showcase").transform;
            BuildBackground(theme, rng, root, new Vector3(0f, 0f, 10f));

            var main = CreatePlatform(root, new Vector3(0f, 0f, 8f), new Vector2(9f, 9f), 2.2f, theme, 0);
            CreatePlatform(root, new Vector3(-8.5f, 1.8f, 13.5f), new Vector2(4.5f, 4.5f), 1.4f, theme, 1);
            CreatePlatform(root, new Vector3(8.5f, -1.2f, 13f), new Vector2(4.2f, 4.2f), 1.4f, theme, 2);

            var decor = new GameObject("Showcase Decor");
            decor.transform.SetParent(main.root, false);
            DecorTree(theme, decor.transform, new Vector3(-2.9f, 0f, 1.7f), 2.4f, false);
            DecorTree(theme, decor.transform, new Vector3(2.7f, 0f, 2.2f), 1.8f, false);
            DecorFlowers(theme, decor.transform, new Vector3(-1.2f, 0f, 3.1f));
            DecorFlowers(theme, decor.transform, new Vector3(1.7f, 0f, -2.8f));
            DecorRock(theme, decor.transform, new Vector3(3.2f, 0f, -1.4f), 1.8f);

            var goal = Spawn("Assets/Prefabs/LevelGoal.prefab", new Vector3(0f, 0f, 11.4f), Quaternion.Euler(0f, 180f, 0f));
            goal.transform.SetParent(root, true);

            for (int i = 0; i < 7; i++)
            {
                float angle = i * 42f;
                Vector3 p = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad) * 5.5f, 1.1f + Mathf.Sin(angle * 0.7f) * 0.4f, 8f + Mathf.Sin(angle * Mathf.Deg2Rad) * 5.5f);
                PlaceCoin(root, p, false);
            }

            var waterfall = B.Primitive(PrimitiveType.Cube, "Waterfall", main.root,
                new Vector3(3.1f, -8f, 3.4f), new Vector3(2.2f, 16f, 0.4f),
                AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Water.mat"), false);
            waterfall.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;

            BuildCamera(null, theme, true, menu ? new Vector3(0f, 2.5f, 8f) : new Vector3(0f, 2.8f, 10.5f));

            if (menu)
            {
                new GameObject("Main Menu", typeof(MainMenuUI));
                var tpc = Camera.main.GetComponent<MenuCameraOrbit>();
                if (tpc != null) { tpc.radius = 21f; tpc.height = 6.5f; tpc.degreesPerSecond = 3.4f; }
            }
            else
            {
                new GameObject("End Screen", typeof(GameOverUI));
                var tpc = Camera.main.GetComponent<MenuCameraOrbit>();
                if (tpc != null) { tpc.radius = 20f; tpc.height = 6f; tpc.degreesPerSecond = 2.2f; }
            }

            var ambient = new GameObject("Ambient FX");
            ambient.transform.SetParent(Camera.main.transform, false);
            ambient.AddComponent<AmbientParticles>().theme = theme.ambientFx;

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/" + sceneName + ".unity");
            AssetDatabase.SaveAssets();
        }
    }
}
