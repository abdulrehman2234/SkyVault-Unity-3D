using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace StylizedPlatformer.EditorTools
{
    /// <summary>One-time project setup: layers, UI sprites, audio prefab, animator and gameplay prefabs.</summary>
    public static class GameSetupBuilder
    {
        public static string ConfigureProject()
        {
            ConfigureLayers();
            ConfigureUiResources();
            BuildSharedMaterials();
            BuildAudioPrefab();
            BuildAnimator();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return "Project configured";
        }

        static void ConfigureLayers()
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (assets == null || assets.Length == 0) return;
            var so = new SerializedObject(assets[0]);
            var layers = so.FindProperty("layers");
            string[] names = { "Ground", "Player", "Platform", "Hazard", "Interactable" };
            for (int i = 0; i < names.Length; i++)
            {
                int index = 8 + i;
                if (index >= layers.arraySize) break;
                var prop = layers.GetArrayElementAtIndex(index);
                if (string.IsNullOrEmpty(prop.stringValue)) prop.stringValue = names[i];
            }
            so.ApplyModifiedProperties();
        }

        static void ConfigureUiResources()
        {
            var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { B.ResourcesUI });
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var g in guids) B.ConfigureSprite(AssetDatabase.GUIDToAssetPath(g));
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
        }

        static void BuildSharedMaterials()
        {
            B.MaterialAsset("M_Hazard", new Color(0.95f, 0.22f, 0.12f), 0.3f, new Color(1f, 0.25f, 0.1f), 2.2f);
            B.MaterialAsset("M_HazardDark", new Color(0.45f, 0.08f, 0.06f), 0.2f, new Color(0.6f, 0.05f, 0.02f), 0.8f);
            B.MaterialAsset("M_Barrier", new Color(0.16f, 0.24f, 0.36f), 0.2f);
            B.MaterialAsset("M_Stone", new Color(0.52f, 0.55f, 0.6f), 0.08f);
            B.MaterialAsset("M_StoneDark", new Color(0.32f, 0.35f, 0.41f), 0.06f);
            B.MaterialAsset("M_Wood", new Color(0.45f, 0.28f, 0.14f), 0.05f);
            B.MaterialAsset("M_Cloud", new Color(0.98f, 0.98f, 1f), 0f, new Color(1f, 1f, 1f), 0.35f);
            B.MaterialAsset("M_Mountain_Meadow", new Color(0.36f, 0.5f, 0.55f), 0.02f);
            B.MaterialAsset("M_Mountain_Sunset", new Color(0.48f, 0.3f, 0.28f), 0.02f);
            B.MaterialAsset("M_Mountain_Frost", new Color(0.68f, 0.76f, 0.86f), 0.02f);
            B.MaterialAsset("M_Mountain_Night", new Color(0.16f, 0.2f, 0.34f), 0.02f);
            B.MaterialAsset("M_Water", new Color(0.45f, 0.8f, 1f), 0.75f, new Color(0.3f, 0.7f, 1f), 1.6f);
            B.MaterialAsset("M_PortalEnergy", new Color(0.3f, 0.9f, 1f), 0.85f, new Color(0.35f, 0.95f, 1f), 4f);
            B.MaterialAsset("M_Yellow", new Color(1f, 0.78f, 0.2f), 0.2f, new Color(1f, 0.7f, 0.1f), 0.6f);
            B.MaterialAsset("M_Green", new Color(0.4f, 0.95f, 0.55f), 0.2f, new Color(0.2f, 1f, 0.4f), 0.8f);
            B.SpriteMaterial("M_Trail", new Color(0.5f, 0.95f, 1f, 0.75f));

            // player material if Phase 1 asset is missing
            var skin = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Characters/Player/Skins/adventurer.png");
            var playerMat = B.MaterialAsset("M_Player", Color.white, 0.12f);
            if (skin != null && playerMat.HasProperty("_BaseMap")) playerMat.SetTexture("_BaseMap", skin);
            EditorUtility.SetDirty(playerMat);
        }

        static void BuildAudioPrefab()
        {
            B.EnsureFolder("Assets/Resources");
            var go = new GameObject("Audio Manager");
            var audio = go.AddComponent<AudioManager>();
            audio.music = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/stylized_platformer_loop.wav");
            audio.sfx = new List<AudioManager.SfxEntry>
            {
                Entry("jump", "Assets/Audio/SFX/jump.wav", 0.9f),
                Entry("coin", "Assets/Audio/SFX/coin_pickup.wav", 0.85f),
                Entry("bounce", "Assets/Audio/SFX/jump_pad_bounce.wav", 0.9f),
                Entry("checkpoint", "Assets/Audio/SFX/checkpoint.wav", 0.85f),
                Entry("win", "Assets/Audio/SFX/win_fanfare.wav", 1f),
                Entry("gameover", "Assets/Audio/SFX/game_over.wav", 0.9f),
                Entry("land", "Assets/Audio/SFX/land.wav", 0.8f, 0.08f),
                Entry("footstep", "Assets/Audio/SFX/footstep.wav", 0.55f, 0.12f),
                Entry("slide", "Assets/Audio/SFX/slide.wav", 0.75f),
                Entry("hit", "Assets/Audio/SFX/hit.wav", 0.95f),
                Entry("respawn", "Assets/Audio/SFX/respawn.wav", 0.85f),
                Entry("crumble", "Assets/Audio/SFX/crumble.wav", 0.8f),
                Entry("spike", "Assets/Audio/SFX/spike.wav", 0.7f, 0.08f),
                Entry("ui_click", "Assets/Audio/UI/click-a.ogg", 0.8f),
            };
            B.SavePrefab(go, "Assets/Resources/AudioManager.prefab");
        }

        static AudioManager.SfxEntry Entry(string id, string path, float volume, float randomPitch = 0.04f)
        {
            return new AudioManager.SfxEntry
            {
                id = id,
                clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path),
                volume = volume,
                pitch = 1f,
                randomPitch = randomPitch
            };
        }

        static AnimationClip Clip(string fbx, string name)
        {
            foreach (var a in AssetDatabase.LoadAllAssetsAtPath(fbx))
                if (a is AnimationClip c && c.name == name) return c;
            return null;
        }

        static void BuildAnimator()
        {
            const string path = "Assets/Animations/PlayerAnimator.controller";
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(path) != null)
                AssetDatabase.DeleteAsset(path);

            var ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
            ctrl.AddParameter("State", AnimatorControllerParameterType.Int);
            ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);

            var sm = ctrl.layers[0].stateMachine;
            var idleClip = Clip("Assets/Art/Characters/Player/Animations/idle.fbx", "Root|Idle");
            var walkClip = Clip("Assets/Art/Characters/Player/Animations/walk.fbx", "Root|Walk");
            var runClip = Clip("Assets/Art/Characters/Player/Animations/run.fbx", "Root|Run");
            var jumpClip = Clip("Assets/Art/Characters/Player/Animations/jump.fbx", "Root|Jump");
            var crouchClip = Clip("Assets/Art/Characters/Player/Animations/crouch.fbx", "Root|Crouch");
            var deathClip = Clip("Assets/Art/Characters/Player/Animations/death.fbx", "Root|Death");

            foreach (var c in new[] { idleClip, walkClip, runClip, crouchClip })
                if (c != null) c.wrapMode = WrapMode.Loop;

            var states = new AnimatorState[8];
            states[0] = AddState(sm, "Idle", idleClip, 1f);
            states[1] = AddState(sm, "Walk", walkClip, 1.15f);
            states[2] = AddState(sm, "Run", runClip, 1.25f);
            states[3] = AddState(sm, "Jump", jumpClip, 1f);
            states[4] = AddState(sm, "Fall", jumpClip, 0.75f);
            states[5] = AddState(sm, "Crouch", crouchClip, 1f);
            states[6] = AddState(sm, "Slide", crouchClip, 1.65f);
            states[7] = AddState(sm, "Death", deathClip, 1f);

            sm.defaultState = states[0];
            for (int i = 0; i < states.Length; i++)
            {
                var t = sm.AddAnyStateTransition(states[i]);
                t.AddCondition(AnimatorConditionMode.Equals, i, "State");
                t.hasExitTime = false;
                t.duration = 0.08f;
                t.canTransitionToSelf = false;
            }

            EditorUtility.SetDirty(ctrl);
        }

        static AnimatorState AddState(AnimatorStateMachine sm, string name, AnimationClip clip, float speed)
        {
            var s = sm.AddState(name);
            s.motion = clip;
            s.speed = speed;
            return s;
        }

        // =================================================================== prefabs

        public static string BuildPrefabs()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var playerMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Player.mat");
            var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Animations/PlayerAnimator.controller");

            BuildPlayer(playerMat, ctrl);
            BuildCoins();
            BuildCheckpoint();
            BuildGoal();
            BuildJumpPad();
            BuildMovingPlatform();
            BuildCrumblingPlatform();
            BuildLowBarrier();
            BuildSpinner();
            BuildBlade();
            BuildPendulum();
            BuildPopupSpikes();
            BuildMovingSaw();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return "Prefabs built";
        }

        static GameObject NewRoot(string name, string layer)
        {
            var go = new GameObject(name);
            B.SetLayer(go, layer);
            return go;
        }

        static void BuildPlayer(Material playerMat, AnimatorController ctrl)
        {
            var root = NewRoot("Player", "Player");
            root.tag = "Player";
            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 1f;
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.linearDamping = 0f;

            var col = root.AddComponent<CapsuleCollider>();
            col.height = 1.8f;
            col.radius = 0.34f;
            col.center = new Vector3(0f, 0.9f, 0f);

            var pc = root.AddComponent<PlayerController>();
            pc.groundMask = LayerMask.GetMask("Ground", "Platform");

            var visual = B.InstantiateModel(B.PlayerModel, root.transform, new Vector3(0f, 0.09f, 0f), Vector3.zero, Vector3.one * 0.45f);
            if (visual != null)
            {
                B.StripColliders(visual);
                if (playerMat != null) B.SetMaterial(visual, playerMat);
                var rootBone = visual.transform.Find("Root");
                if (rootBone == null)
                {
                    foreach (var t in visual.GetComponentsInChildren<Transform>(true))
                        if (t.name == "Root") { rootBone = t; break; }
                }
                if (rootBone != null)
                {
                    var legacy = rootBone.GetComponent<Animation>();
                    if (legacy == null) legacy = rootBone.gameObject.AddComponent<Animation>();
                    legacy.playAutomatically = false;
                    legacy.cullingType = AnimationCullingType.AlwaysAnimate;
                    string[] clipNames = { "Idle", "Walk", "Run", "Jump", "Crouch", "Death" };
                    foreach (var clipName in clipNames)
                    {
                        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Animations/" + clipName + ".anim");
                        if (clip != null) legacy.AddClip(clip, clipName);
                    }
                    var jumpClip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Animations/Jump.anim");
                    if (jumpClip != null) legacy.AddClip(jumpClip, "Fall");
                    var crouchClip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Animations/Crouch.anim");
                    if (crouchClip != null) legacy.AddClip(crouchClip, "Slide");
                }
            }

            var trailGo = new GameObject("Sprint Trail");
            trailGo.transform.SetParent(root.transform, false);
            trailGo.transform.localPosition = new Vector3(0f, 0.85f, 0f);
            trailGo.layer = LayerMask.NameToLayer("Player");
            var trail = trailGo.AddComponent<TrailRenderer>();
            trail.time = 0.4f;
            trail.startWidth = 0.4f;
            trail.endWidth = 0.02f;
            trail.minVertexDistance = 0.08f;
            trail.material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Trail.mat");
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(new Color(0.5f, 0.95f, 1f), 0f), new GradientColorKey(new Color(0.2f, 0.5f, 1f), 1f) },
                new[] { new GradientAlphaKey(0.6f, 0f), new GradientAlphaKey(0f, 1f) });
            trail.colorGradient = grad;
            trail.emitting = false;
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            trail.receiveShadows = false;

            B.SavePrefab(root, "Assets/Prefabs/Player.prefab");
        }

        static GameObject CoinRoot(string name, bool bonus, float scale)
        {
            var root = NewRoot(name, "Interactable");
            var vis = B.InstantiateModel(B.Platformer + "/coin-gold.fbx", root.transform, new Vector3(0f, -0.28f * scale, 0f), new Vector3(0f, 90f, 0f), Vector3.one * (1.4f * scale));
            if (vis != null) B.StripColliders(vis);
            B.AddSphere(root, Vector3.zero, 0.42f * scale, true);
            var coin = root.AddComponent<CoinCollectible>();
            coin.isBonus = bonus;
            coin.bobHeight = 0.14f;
            coin.spinSpeed = bonus ? 190f : 155f;
            if (bonus)
            {
                var light = B.AddLight(root, Vector3.zero, new Color(0.35f, 0.9f, 1f), 2.2f, 1.4f);
                light.transform.localPosition = Vector3.zero;
            }
            return root;
        }

        static void BuildCoins()
        {
            B.SavePrefab(CoinRoot("Coin", false, 1f), "Assets/Prefabs/Coin.prefab");
            B.SavePrefab(CoinRoot("Bonus Coin", true, 1.2f), "Assets/Prefabs/BonusCoin.prefab");
        }

        static void BuildCheckpoint()
        {
            var root = NewRoot("Checkpoint", "Interactable");
            B.Primitive(PrimitiveType.Cylinder, "Base", root.transform, new Vector3(0f, 0.03f, 0f), new Vector3(0.65f, 0.03f, 0.65f),
                AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Stone.mat"), false);
            var flag = B.InstantiateModel(B.Platformer + "/flag.fbx", root.transform, Vector3.zero, Vector3.zero, Vector3.one * 1.8f);
            if (flag != null) B.StripColliders(flag);
            var spawn = new GameObject("Spawn Point");
            spawn.transform.SetParent(root.transform, false);
            spawn.transform.localPosition = new Vector3(0f, 0.15f, -0.9f);

            var renderer = flag != null ? flag.GetComponentInChildren<Renderer>() : null;
            var cp = root.AddComponent<Checkpoint>();
            cp.spawnPoint = spawn.transform;
            cp.flagRenderer = renderer;
            cp.glow = B.AddLight(root, new Vector3(0f, 1.1f, 0f), new Color(1f, 0.85f, 0.4f), 5f, 1.2f);

            B.AddBox(root, new Vector3(0f, 1.1f, 0f), new Vector3(2.2f, 2.2f, 1.6f), true);
            B.SavePrefab(root, "Assets/Prefabs/Checkpoint.prefab");
        }

        static void BuildGoal()
        {
            var root = NewRoot("Level Goal", "Interactable");
            var arch = B.InstantiateModel(B.Platformer + "/door-large-open.fbx", root.transform, Vector3.zero, new Vector3(0f, 180f, 0f), Vector3.one * 3f);
            if (arch != null) B.StripColliders(arch);

            var energy = B.Primitive(PrimitiveType.Sphere, "Portal Energy", root.transform,
                new Vector3(0f, 2.3f, 0f), new Vector3(1.7f, 2.3f, 0.12f),
                AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_PortalEnergy.mat"), false);

            var star = B.InstantiateModel(B.Platformer + "/star.fbx", root.transform, new Vector3(0f, 5.1f, 0f), Vector3.zero, Vector3.one * 2.2f);
            if (star != null) B.StripColliders(star);
            B.AddLight(root, new Vector3(0f, 2.4f, 0.5f), new Color(0.35f, 0.9f, 1f), 9f, 3.2f);
            B.AddBox(root, new Vector3(0f, 2.5f, 0f), new Vector3(4f, 5.2f, 2.2f), true);

            var goal = root.AddComponent<LevelGoal>();
            goal.spinTarget = star != null ? star.transform : root.transform;
            B.SavePrefab(root, "Assets/Prefabs/LevelGoal.prefab");
        }

        static void BuildJumpPad()
        {
            var root = NewRoot("Jump Pad", "Interactable");
            var spring = B.InstantiateModel(B.Platformer + "/spring.fbx", root.transform, Vector3.zero, Vector3.zero, Vector3.one * 1.8f);
            if (spring != null) B.StripColliders(spring);
            B.AddLight(root, new Vector3(0f, 0.4f, 0f), new Color(0.4f, 0.9f, 1f), 3f, 0.9f);
            B.AddBox(root, new Vector3(0f, 0.55f, 0f), new Vector3(1.7f, 1.2f, 1.7f), true);
            var pad = root.AddComponent<JumpPad>();
            pad.springVisual = spring != null ? spring.transform : root.transform;
            pad.bounceForce = 18.5f;
            B.SavePrefab(root, "Assets/Prefabs/JumpPad.prefab");
        }

        static void BuildMovingPlatform()
        {
            var root = NewRoot("Moving Platform", "Platform");
            var rb = root.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.constraints = RigidbodyConstraints.FreezeRotation;

            var visual = B.InstantiateModel(B.Platformer + "/block-grass-large.fbx", root.transform,
                new Vector3(0f, -1f, 0f), Vector3.zero, new Vector3(1.6f, 1f, 1.6f));
            if (visual != null) B.StripColliders(visual);

            var glow = B.Primitive(PrimitiveType.Cylinder, "Glow Ring", root.transform,
                new Vector3(0f, -1.02f, 0f), new Vector3(1.75f, 0.02f, 1.75f),
                AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_PortalEnergy.mat"), false);
            glow.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            B.AddBox(root, new Vector3(0f, -0.5f, 0f), new Vector3(3.33f, 1f, 3.33f), false);
            B.AddBox(root, new Vector3(0f, 1.1f, 0f), new Vector3(3.2f, 2.2f, 3.2f), true);
            var mp = root.AddComponent<MovingPlatform>();
            mp.offsets = new[] { Vector3.zero, new Vector3(3f, 0f, 0f) };
            mp.travelTime = 3.2f;
            B.SavePrefab(root, "Assets/Prefabs/MovingPlatform.prefab");
        }

        static void BuildCrumblingPlatform()
        {
            var root = NewRoot("Crumbling Platform", "Platform");
            var visual = B.InstantiateModel(B.Platformer + "/block-grass-large.fbx", root.transform,
                new Vector3(0f, -0.8f, 0f), Vector3.zero, new Vector3(1.5f, 0.8f, 1.5f));
            if (visual != null) B.StripColliders(visual);
            var solid = B.AddBox(root, new Vector3(0f, -0.4f, 0f), new Vector3(3.12f, 0.8f, 3.12f), false);
            var zone = B.AddBox(root, new Vector3(0f, 1f, 0f), new Vector3(3f, 2f, 3f), true);
            var cp = root.AddComponent<CrumblingPlatform>();
            cp.visual = visual != null ? visual.transform : null;
            cp.solidCollider = solid;
            cp.triggerZone = zone;
            B.SavePrefab(root, "Assets/Prefabs/CrumblingPlatform.prefab");
        }

        static void BuildLowBarrier()
        {
            var root = NewRoot("Low Barrier", "Ground");
            var dark = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Barrier.mat");
            var yellow = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Yellow.mat");
            B.Primitive(PrimitiveType.Cube, "Post L", root.transform, new Vector3(-1.75f, 0.8f, 0f), new Vector3(0.28f, 1.6f, 0.42f), dark);
            B.Primitive(PrimitiveType.Cube, "Post R", root.transform, new Vector3(1.75f, 0.8f, 0f), new Vector3(0.28f, 1.6f, 0.42f), dark);
            B.Primitive(PrimitiveType.Cube, "Beam", root.transform, new Vector3(0f, 1.35f, 0f), new Vector3(3.7f, 0.34f, 0.46f), dark);
            B.Primitive(PrimitiveType.Cube, "Warning Stripe", root.transform, new Vector3(0f, 1.35f, 0.26f), new Vector3(3.3f, 0.14f, 0.06f), yellow, false);
            B.SavePrefab(root, "Assets/Prefabs/Obstacles/LowBarrier.prefab");
        }

        static void BuildSpinner()
        {
            var root = NewRoot("Spinning Sweeper", "Hazard");
            var stone = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Stone.mat");
            var hazard = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Hazard.mat");
            var pillar = B.Primitive(PrimitiveType.Cube, "Pillar", root.transform, new Vector3(0f, 0.9f, 0f), new Vector3(0.55f, 1.8f, 0.55f), stone);
            pillar.layer = LayerMask.NameToLayer("Ground");

            var bar = B.Primitive(PrimitiveType.Cube, "Sweeper Bar", root.transform, new Vector3(0f, 0.95f, 0f), new Vector3(7f, 0.3f, 0.5f), hazard, false);
            bar.layer = LayerMask.NameToLayer("Hazard");
            var trigger = B.AddBox(bar, Vector3.zero, new Vector3(7.1f, 0.5f, 0.7f), true);
            trigger.isTrigger = true;
            bar.AddComponent<Hazard>();

            B.Primitive(PrimitiveType.Sphere, "Cap L", bar.transform, new Vector3(-0.48f, 0f, 0f), new Vector3(0.08f, 0.09f, 0.09f), hazard, false);
            B.Primitive(PrimitiveType.Sphere, "Cap R", bar.transform, new Vector3(0.48f, 0f, 0f), new Vector3(0.08f, 0.09f, 0.09f), hazard, false);

            var spin = root.AddComponent<SpinningSweeper>();
            spin.degreesPerSecond = 85f;
            B.SavePrefab(root, "Assets/Prefabs/Obstacles/SpinningSweeper.prefab");
        }

        static void BuildBlade()
        {
            var root = NewRoot("Rotating Blade", "Ground");
            var stone = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Stone.mat");
            var hazard = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Hazard.mat");
            B.Primitive(PrimitiveType.Cube, "Post", root.transform, new Vector3(0f, 0.8f, 0f), new Vector3(0.35f, 1.6f, 0.35f), stone);

            var blade = new GameObject("Blade");
            blade.transform.SetParent(root.transform, false);
            blade.transform.localPosition = new Vector3(0f, 1.55f, 0f);
            blade.layer = LayerMask.NameToLayer("Hazard");
            var saw = B.InstantiateModel(B.Platformer + "/saw.fbx", blade.transform, Vector3.zero, Vector3.zero, Vector3.one * 2.6f);
            if (saw != null)
            {
                B.StripColliders(saw);
                B.SetMaterial(saw, hazard);
            }
            B.AddSphere(blade, Vector3.zero, 1.05f, true).isTrigger = true;
            blade.AddComponent<Hazard>();
            var rot = blade.AddComponent<RotatingBlade>();
            rot.localAxis = new Vector3(0f, 0f, 1f);
            rot.degreesPerSecond = 280f;
            B.SavePrefab(root, "Assets/Prefabs/Obstacles/RotatingBlade.prefab");
        }

        static void BuildPendulum()
        {
            var root = NewRoot("Pendulum Hammer", "Ground");
            var stone = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Stone.mat");
            var wood = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Wood.mat");
            var hazard = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Hazard.mat");
            B.Primitive(PrimitiveType.Cube, "Post L", root.transform, new Vector3(-2.2f, 2f, 0f), new Vector3(0.35f, 4f, 0.35f), stone);
            B.Primitive(PrimitiveType.Cube, "Post R", root.transform, new Vector3(2.2f, 2f, 0f), new Vector3(0.35f, 4f, 0.35f), stone);
            B.Primitive(PrimitiveType.Cube, "Top Beam", root.transform, new Vector3(0f, 4f, 0f), new Vector3(4.6f, 0.35f, 0.35f), stone);

            var pivot = new GameObject("Pivot");
            pivot.transform.SetParent(root.transform, false);
            pivot.transform.localPosition = new Vector3(0f, 4f, 0f);
            var arm = B.Primitive(PrimitiveType.Cylinder, "Arm", pivot.transform, new Vector3(0f, -1.3f, 0f), new Vector3(0.12f, 1.3f, 0.12f), wood, false);

            var head = B.Primitive(PrimitiveType.Sphere, "Hammer Head", pivot.transform, new Vector3(0f, -2.7f, 0f), new Vector3(1.1f, 1.1f, 1.1f), hazard, false);
            head.layer = LayerMask.NameToLayer("Hazard");
            B.AddSphere(head, Vector3.zero, 0.62f, true).isTrigger = true;
            head.AddComponent<Hazard>();

            var pend = pivot.AddComponent<PendulumHammer>();
            pend.amplitude = 52f;
            pend.period = 2.4f;
            pend.axis = Vector3.forward;
            B.SavePrefab(root, "Assets/Prefabs/Obstacles/PendulumHammer.prefab");
        }

        static void BuildPopupSpikes()
        {
            var root = NewRoot("Popup Spikes", "Ground");
            var stone = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_StoneDark.mat");
            B.Primitive(PrimitiveType.Cube, "Base", root.transform, new Vector3(0f, 0.03f, 0f), new Vector3(2.5f, 0.1f, 2.5f), stone);

            var spikes = new GameObject("Spike Group");
            spikes.transform.SetParent(root.transform, false);
            spikes.transform.localPosition = new Vector3(0f, -0.6f, 0f);
            spikes.layer = LayerMask.NameToLayer("Hazard");
            var model = B.InstantiateModel(B.Platformer + "/trap-spikes.fbx", spikes.transform, Vector3.zero, Vector3.zero, Vector3.one * 3f);
            if (model != null) B.StripColliders(model);
            var trigger = B.AddBox(spikes, new Vector3(0f, 0.25f, 0f), new Vector3(1.95f, 0.7f, 1.95f), true);
            trigger.isTrigger = true;
            spikes.AddComponent<Hazard>();

            var pop = root.AddComponent<PopupSpike>();
            pop.spikeGroup = spikes.transform;
            pop.hazardCollider = trigger;
            pop.upTime = 0.9f;
            pop.downTime = 1.5f;
            pop.upHeight = 1.15f;
            B.SavePrefab(root, "Assets/Prefabs/Obstacles/PopupSpikes.prefab");
        }

        static void BuildMovingSaw()
        {
            var root = NewRoot("Moving Saw", "Hazard");
            var rail = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_HazardDark.mat");
            var hazard = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Hazard.mat");
            var railGo = B.Primitive(PrimitiveType.Cube, "Rail", root.transform, new Vector3(0f, 0.65f, 0f), new Vector3(7f, 0.08f, 0.16f), rail, false);

            var sawHolder = new GameObject("Saw");
            sawHolder.transform.SetParent(root.transform, false);
            sawHolder.transform.localPosition = new Vector3(0f, 1.05f, 0f);
            sawHolder.layer = LayerMask.NameToLayer("Hazard");
            var saw = B.InstantiateModel(B.Platformer + "/saw.fbx", sawHolder.transform, Vector3.zero, Vector3.zero, Vector3.one * 2.2f);
            if (saw != null)
            {
                B.StripColliders(saw);
                B.SetMaterial(saw, hazard);
            }
            B.AddSphere(sawHolder, Vector3.zero, 0.95f, true).isTrigger = true;
            sawHolder.AddComponent<Hazard>();

            var mover = root.AddComponent<MovingSaw>();
            mover.offsets = new[] { new Vector3(-3.2f, 0f, 0f), new Vector3(3.2f, 0f, 0f) };
            mover.speed = 2.6f;
            mover.spinVisual = sawHolder.transform;
            B.SavePrefab(root, "Assets/Prefabs/Obstacles/MovingSaw.prefab");
        }
    }
}
