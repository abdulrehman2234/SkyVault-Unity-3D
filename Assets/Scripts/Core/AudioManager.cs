using System.Collections.Generic;
using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>
    /// Global music + SFX player. Created from Resources/AudioManager.prefab so all
    /// clips are wired in the editor, then persisted across scene loads.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [System.Serializable]
        public class SfxEntry
        {
            public string id;
            public AudioClip clip;
            [Range(0f, 1f)] public float volume = 1f;
            [Range(0.5f, 1.5f)] public float pitch = 1f;
            [Range(0f, 0.3f)] public float randomPitch = 0.04f;
        }

        public AudioClip music;
        public List<SfxEntry> sfx = new List<SfxEntry>();

        AudioSource musicSource;
        AudioSource sfxSource;
        AudioSource uiSource;
        readonly Dictionary<string, SfxEntry> lookup = new Dictionary<string, SfxEntry>();

        public static AudioManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            var prefab = Resources.Load<AudioManager>("AudioManager");
            if (prefab != null) Instantiate(prefab);
            else new GameObject("Audio Manager").AddComponent<AudioManager>();
            return Instance;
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

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.spatialBlend = 0f;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;

            uiSource = gameObject.AddComponent<AudioSource>();
            uiSource.playOnAwake = false;
            uiSource.spatialBlend = 0f;

            lookup.Clear();
            foreach (var e in sfx)
                if (e != null && !string.IsNullOrEmpty(e.id) && e.clip != null)
                    lookup[e.id] = e;

            ApplyVolumes();
        }

        void Start()
        {
            if (music != null && !musicSource.isPlaying)
            {
                musicSource.clip = music;
                musicSource.Play();
            }
        }

        public void ApplyVolumes()
        {
            var s = SettingsManager.Instance;
            float master = s != null ? s.MasterVolume : 1f;
            float musicVol = s != null ? s.MusicVolume : 0.75f;
            float sfxVol = s != null ? s.SfxVolume : 0.9f;
            if (musicSource != null) musicSource.volume = master * musicVol * 0.7f;
            if (sfxSource != null) sfxSource.volume = master * sfxVol;
            if (uiSource != null) uiSource.volume = master * sfxVol * 0.8f;
        }

        public void PlayMusic(AudioClip clip = null)
        {
            if (clip != null) music = clip;
            if (music == null || musicSource == null) return;
            if (musicSource.clip == music && musicSource.isPlaying) return;
            musicSource.clip = music;
            musicSource.Play();
        }

        public void StopMusic()
        {
            if (musicSource != null) musicSource.Stop();
        }

        public void PlaySfx(string id, float volumeScale = 1f)
        {
            if (sfxSource == null) return;
            if (!lookup.TryGetValue(id, out var e)) return;
            sfxSource.pitch = Mathf.Clamp(e.pitch + Random.Range(-e.randomPitch, e.randomPitch), 0.4f, 2f);
            sfxSource.PlayOneShot(e.clip, volumeScale * e.volume);
        }

        public void PlayUi(string id = "ui_click", float volumeScale = 1f)
        {
            if (uiSource == null) return;
            if (!lookup.TryGetValue(id, out var e)) return;
            uiSource.pitch = Mathf.Clamp(e.pitch + Random.Range(-e.randomPitch, e.randomPitch), 0.6f, 1.6f);
            uiSource.PlayOneShot(e.clip, volumeScale * e.volume);
        }
    }
}
