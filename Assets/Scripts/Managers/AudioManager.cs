using System;
using UnityEngine;
using UnityEngine.Audio;

namespace Managers
{
    public class AudioManager : MonoBehaviour
    {
        [Header("References")] 
        [SerializeField] private GameFlowManager gameFlow;
        
        [Header("Snapshots")]
        [SerializeField] private AudioMixerSnapshot gameplaySnapshot;
        [SerializeField] private AudioMixerSnapshot pausedSnapshot;
        [SerializeField] private AudioMixerSnapshot gameOverSnapshot;

        [Min(0f)] 
        [SerializeField] private float snapshotTransitionDuration = 0.25f;
        
        [Header("Audio Sources and Mixers")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource uiSource;
        [SerializeField] private AudioMixer audioMixer;
        
        [Header("Music")]
        [SerializeField] private AudioClip startingMusic;
        

        private const string MasterParameter = "MasterVolume";
        private const string MusicParameter = "MusicVolume";
        private const string SfxParameter = "SFXVolume";

        private const string MasterPreference = "Audio.Master";
        private const string MusicPreference = "Audio.Music";
        private const string SfxPreference = "Audio.SFX";
        
        private const float DefaultMasterVolume = 1.0f;
        private const float DefaultMusicVolume = 0.25f;
        private const float DefaultSfxVolume = 0.8f;

        private const float MinimumDecibels = -80f;
        
        public float MasterVolume { get; private set; }
        public float MusicVolume { get; private set; }
        public float SfxVolume { get; private set; }

        private void Awake()
        {
            float master =  PlayerPrefs.GetFloat(MasterPreference, DefaultMasterVolume);
            float music =  PlayerPrefs.GetFloat(MusicPreference, DefaultMusicVolume);
            float sfx =  PlayerPrefs.GetFloat(SfxPreference, DefaultSfxVolume);
            
            SetMasterVolume(master);
            SetMusicVolume(music);
            SetSfxVolume(sfx);
        }

        private void OnEnable()
        {
            gameFlow.StateChanged += HandleGameStateChanged;
        }

        private void OnDisable()
        {
            gameFlow.StateChanged -= HandleGameStateChanged;
        }

        private void Start()
        {
            ApplySnapshot(gameFlow.State, 0f);
            PlayMusic(startingMusic);
        }

        public void SaveSettings()
        {
            PlayerPrefs.Save();
        }

        public void SetMasterVolume(float volume)
        {
            MasterVolume = Mathf.Clamp01(volume);
            ApplyVolume(MasterParameter, MasterVolume);
            PlayerPrefs.SetFloat(MasterPreference, MasterVolume);
        }

        public void SetMusicVolume(float volume)
        {
            MusicVolume = Mathf.Clamp01(volume);
            ApplyVolume(MusicParameter, MusicVolume);
            PlayerPrefs.SetFloat(MusicPreference, MusicVolume);
        }

        public void SetSfxVolume(float volume)
        {
            SfxVolume = Mathf.Clamp01(volume);
            ApplyVolume(SfxParameter, SfxVolume);
            PlayerPrefs.SetFloat(SfxPreference, SfxVolume);
        }

        private void HandleGameStateChanged(GameState state)
        {
            ApplySnapshot(state, snapshotTransitionDuration);
        }

        private void ApplySnapshot(GameState state, float duration)
        {
            AudioMixerSnapshot snapshot = state switch
            {
                GameState.Paused => pausedSnapshot,
                GameState.GameOver => gameOverSnapshot,
                _ => gameplaySnapshot
            };
            
            snapshot.TransitionTo(duration);
        }

        private void ApplyVolume(string parameter, float linearVolume)
        {
            float decibels = linearVolume <= 0.0001f ? MinimumDecibels : Mathf.Log10(linearVolume) * 20f;
            
            audioMixer.SetFloat(parameter, decibels);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || musicSource.clip == clip)
            {
                return;
            }
            
            musicSource.clip = clip;
            musicSource.Play();
        }
        
        public void PlaySfx(AudioClip clip, float volume = 1f)
        {
            if (clip != null)
            {
                sfxSource.PlayOneShot(clip, volume);
            }
        }
        
        public void PlayUI(AudioClip clip, float volume = 1f)
        {
            if (clip != null)
            {
                uiSource.PlayOneShot(clip, volume);
            }
        }
        
        public void StopMusic()
        {
            musicSource.Stop();
            musicSource.clip = null;
        }
    }
}
