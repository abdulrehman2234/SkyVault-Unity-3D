using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace StylizedPlatformer.EditorTools
{
    /// <summary>Shared helpers for the procedural world/prefab builders.</summary>
    public static class B
    {
        public const string Platformer = "Assets/Art/Environment/PlatformerKit";
        public const string Nature = "Assets/Art/Environment/NatureKit";
        public const string PlayerModel = "Assets/Art/Characters/Player/Models/character-medium.fbx";
        public const string Prefabs = "Assets/Prefabs";
        public const string Materials = "Assets/Materials";
        public const string Scenes = "Assets/Scenes";
        public const string ResourcesUI = "Assets/Resources/UI";

        static readonly Dictionary<string, Material> tintCache = new Dictionary<string, Material>();

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            string leaf = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }

        public static GameObject LoadModel(string path) => AssetDatabase.LoadAssetAtPath<GameObject>(path);

        public static GameObject InstantiateModel(string path, Transform parent, Vector3 localPos, Vector3 localEuler, Vector3 localScale)
        {
            var asset = LoadModel(path);
            if (asset == null)
            {
                Debug.LogWarning("Missing model " + path);
                return null;
            }
            var go = (GameObject)Object.Instantiate(asset);
            go.name = asset.name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localEulerAngles = localEuler;
            go.transform.localScale = localScale;
            return go;
        }

        public static GameObject Primitive(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat, bool keepCollider = true)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            if (!keepCollider)
            {
                var col = go.GetComponent<Collider>();
                if (col != null) Object.DestroyImmediate(col);
            }
            if (mat != null)
            {
                var renderer = go.GetComponent<Renderer>();
                if (renderer != null) renderer.sharedMaterial = mat;
            }
            return go;
        }

        public static Material MaterialAsset(string name, Color color, float smoothness = 0.15f,
            Color? emission = null, float emissionIntensity = 1f)
        {
            string path = Materials + "/" + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (mat == null)
            {
                mat = new Material(shader);
                EnsureFolder(Materials);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.shader = shader;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0f);
            if (emission.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", emission.Value * emissionIntensity);
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            else
            {
                mat.DisableKeyword("_EMISSION");
                if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", Color.black);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        public static Material SpriteMaterial(string name, Color color)
        {
            string path = Materials + "/" + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            var shader = Shader.Find("Sprites/Default");
            if (mat == null)
            {
                mat = new Material(shader);
                EnsureFolder(Materials);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.shader = shader;
            mat.color = color;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        public static Material FindMaterial(string fbxPath, string name)
        {
            foreach (var a in AssetDatabase.LoadAllAssetsAtPath(fbxPath))
                if (a is Material m && m.name == name) return m;
            return null;
        }

        public static Material Tinted(Material source, Color tint, string theme)
        {
            if (source == null) return null;
            if (tint == Color.white) return source;
            string key = theme + "_" + source.name;
            if (tintCache.TryGetValue(key, out var cached) && cached != null) return cached;

            string safe = source.name.Replace(" ", "").Replace("(", "").Replace(")", "");
            string path = Materials + "/Theme_" + theme + "_" + safe + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(source);
                EnsureFolder(Materials);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.CopyPropertiesFromMaterial(source);
            }
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", tint);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", tint);
            EditorUtility.SetDirty(mat);
            tintCache[key] = mat;
            return mat;
        }

        public static void ApplyTheme(GameObject root, Color tint, string theme)
        {
            if (tint == Color.white) return;
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                var mats = r.sharedMaterials;
                bool changed = false;
                for (int i = 0; i < mats.Length; i++)
                {
                    var tinted = Tinted(mats[i], tint, theme);
                    if (tinted != null && tinted != mats[i]) { mats[i] = tinted; changed = true; }
                }
                if (changed) r.sharedMaterials = mats;
            }
        }

        public static void SetMaterial(GameObject root, Material mat)
        {
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                r.sharedMaterial = mat;
        }

        public static void StripColliders(GameObject root)
        {
            foreach (var c in root.GetComponentsInChildren<Collider>(true))
                Object.DestroyImmediate(c);
        }

        public static void SetLayer(GameObject root, string layerName)
        {
            int layer = LayerMask.NameToLayer(layerName);
            if (layer < 0) layer = 0;
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                t.gameObject.layer = layer;
        }

        public static BoxCollider AddBox(GameObject go, Vector3 center, Vector3 size, bool trigger = false)
        {
            var box = go.AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
            box.isTrigger = trigger;
            return box;
        }

        public static SphereCollider AddSphere(GameObject go, Vector3 center, float radius, bool trigger = false)
        {
            var sphere = go.AddComponent<SphereCollider>();
            sphere.center = center;
            sphere.radius = radius;
            sphere.isTrigger = trigger;
            return sphere;
        }

        public static Bounds BoundsOf(GameObject root)
        {
            var rs = root.GetComponentsInChildren<Renderer>(true);
            if (rs.Length == 0) return new Bounds(root.transform.position, Vector3.zero);
            Bounds b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            return b;
        }

        public static Light AddLight(GameObject parent, Vector3 localPos, Color color, float range, float intensity, LightType type = LightType.Point)
        {
            var go = new GameObject("Light");
            go.transform.SetParent(parent.transform, false);
            go.transform.localPosition = localPos;
            var l = go.AddComponent<Light>();
            l.type = type;
            l.color = color;
            l.range = range;
            l.intensity = intensity;
            l.shadows = LightShadows.None;
            return l;
        }

        public static GameObject SavePrefab(GameObject root, string path, bool destroy = true)
        {
            EnsureFolder(Path.GetDirectoryName(path)?.Replace('\\', '/'));
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
                AssetDatabase.DeleteAsset(path);
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            if (destroy) Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            return prefab;
        }

        public static void ConfigureSprite(string assetPath)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) return;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 1024;
            importer.SaveAndReimport();
        }
    }
}
