using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace StylizedPlatformer
{
    /// <summary>
    /// Persists and applies player options (audio, camera, graphics) via PlayerPrefs.
    /// Lives on a DontDestroyOnLoad object so every scene shares one instance.
    /// </summary>
    public class SettingsManager : MonoBehaviour
    {
        public static SettingsManager Instance { get; private set; }

        public const string KeyMaster = "opt.master";
        public const string KeyMusic = "opt.music";
        public const string KeySfx = "opt.sfx";
        public const string KeySensitivity = "opt.sensitivity";
        public const string KeyInvertY = "opt.invertY";
        public const string KeyQuality = "opt.quality";
        public const string KeyFullscreen = "opt.fullscreen";
        public const string KeyVsync = "opt.vsync";
        public const string KeyResolution = "opt.resolution";

        public float MasterVolume { get; private set; } = 1f;
        public float MusicVolume { get; private set; } = 0.75f;
        public float SfxVolume { get; private set; } = 0.9f;
        public float CameraSensitivity { get; private set; } = 1f;
        public bool InvertY { get; private set; }
        public int QualityPreset { get; private set; } = 2;       // 0 low, 1 medium, 2 high
        public bool Fullscreen { get; private set; } = true;
        public bool VSync { get; private set; } = true;
        public int ResolutionIndex { get; private set; } = -1;

        public event System.Action Changed;

        public static SettingsManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("Settings Manager");
            return go.AddComponent<SettingsManager>();
        }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Load();
        }

        void Start()
        {
            ApplyAll();
        }

        public void Load()
        {
            MasterVolume = PlayerPrefs.GetFloat(KeyMaster, 1f);
            MusicVolume = PlayerPrefs.GetFloat(KeyMusic, 0.75f);
            SfxVolume = PlayerPrefs.GetFloat(KeySfx, 0.9f);
            CameraSensitivity = PlayerPrefs.GetFloat(KeySensitivity, 1f);
            InvertY = PlayerPrefs.GetInt(KeyInvertY, 0) == 1;
            QualityPreset = PlayerPrefs.GetInt(KeyQuality, 2);
            Fullscreen = PlayerPrefs.GetInt(KeyFullscreen, 1) == 1;
            VSync = PlayerPrefs.GetInt(KeyVsync, 1) == 1;
            ResolutionIndex = PlayerPrefs.GetInt(KeyResolution, -1);
        }

        public void Save()
        {
            PlayerPrefs.SetFloat(KeyMaster, MasterVolume);
            PlayerPrefs.SetFloat(KeyMusic, MusicVolume);
            PlayerPrefs.SetFloat(KeySfx, SfxVolume);
            PlayerPrefs.SetFloat(KeySensitivity, CameraSensitivity);
            PlayerPrefs.SetInt(KeyInvertY, InvertY ? 1 : 0);
            PlayerPrefs.SetInt(KeyQuality, QualityPreset);
            PlayerPrefs.SetInt(KeyFullscreen, Fullscreen ? 1 : 0);
            PlayerPrefs.SetInt(KeyVsync, VSync ? 1 : 0);
            PlayerPrefs.SetInt(KeyResolution, ResolutionIndex);
            PlayerPrefs.Save();
            ApplyAll();
            Changed?.Invoke();
        }

        public void SetMaster(float v) { MasterVolume = Mathf.Clamp01(v); Save(); }
        public void SetMusic(float v) { MusicVolume = Mathf.Clamp01(v); Save(); }
        public void SetSfx(float v) { SfxVolume = Mathf.Clamp01(v); Save(); }
        public void SetSensitivity(float v) { CameraSensitivity = Mathf.Clamp(v, 0.25f, 3f); Save(); }
        public void SetInvertY(bool v) { InvertY = v; Save(); }
        public void SetQuality(int v) { QualityPreset = Mathf.Clamp(v, 0, 2); Save(); }
        public void SetFullscreen(bool v) { Fullscreen = v; Save(); }
        public void SetVSync(bool v) { VSync = v; Save(); }
        public void SetResolution(int index) { ResolutionIndex = index; Save(); }

        public void ApplyAll()
        {
            ApplyAudio();
            ApplyQuality();
            ApplyDisplay();
        }

        public void ApplyAudio()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.ApplyVolumes();
        }

        void ApplyQuality()
        {
            int count = QualitySettings.names != null ? QualitySettings.names.Length : 1;
            int level = QualityPreset switch
            {
                0 => 0,
                1 => Mathf.Clamp(count / 2, 0, count - 1),
                _ => Mathf.Max(0, count - 1)
            };
            if (QualitySettings.GetQualityLevel() != level)
                QualitySettings.SetQualityLevel(level, true);

            QualitySettings.vSyncCount = VSync ? 1 : 0;

            var urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (urp != null)
            {
                urp.shadowDistance = QualityPreset switch
                {
                    0 => 30f,
                    1 => 60f,
                    _ => 120f
                };
                urp.shadowCascadeCount = QualityPreset == 0 ? 1 : (QualityPreset == 1 ? 2 : 4);
                urp.supportsHDR = QualityPreset > 0;
                urp.msaaSampleCount = QualityPreset == 0 ? 1 : (QualityPreset == 1 ? 2 : 4);
            }
        }

        void ApplyDisplay()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            // The canvas size follows the browser window; fullscreen is handled by the
            // WebGL player's fullscreen button (it requires a user click).
            return;
#else
            Screen.fullScreen = Fullscreen;
            var list = DistinctResolutions();
            if (ResolutionIndex >= 0 && ResolutionIndex < list.Count)
            {
                var res = list[ResolutionIndex];
                Screen.SetResolution(res.width, res.height, Fullscreen);
            }
#endif
        }

        public static string QualityName(int preset) => preset switch
        {
            0 => "Low",
            1 => "Medium",
            _ => "High"
        };

        public static List<Resolution> DistinctResolutions()
        {
            var list = new List<Resolution>();
            var seen = new HashSet<string>();
            if (Screen.resolutions != null)
            {
                foreach (var r in Screen.resolutions)
                {
                    string key = r.width + "x" + r.height;
                    if (seen.Add(key)) list.Add(r);
                }
            }
            list.Sort((a, b) => (a.width * a.height).CompareTo(b.width * b.height));
            return list;
        }

        public static string ResolutionLabel(int index)
        {
            var list = DistinctResolutions();
            if (index >= 0 && index < list.Count) return list[index].width + "x" + list[index].height;
            return "Native";
        }

        public static int StepResolution(int current, int direction)
        {
            var list = DistinctResolutions();
            if (list.Count == 0) return -1;
            // -1 (native) sits after the list, so stepping up from the largest wraps to native.
            int position = current + 1; // 0 = native, 1..n = resolutions
            int count = list.Count + 1;
            position = (position + direction + count) % count;
            return position - 1;
        }
    }
}
