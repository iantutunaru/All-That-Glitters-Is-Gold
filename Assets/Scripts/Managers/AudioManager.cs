using System;
using UnityEngine;
using UnityEngine.Audio;

namespace Managers
{
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource uiSource;
        [SerializeField] private AudioMixer audioMixer;

        private const string MasterParameter = "MasterVolume";
        private const string MusicParameter = "MusicVolume";
        private const string SfxParameter = "SFXVolume";

        private const string MasterPreference = "Audio.Master";
        private const string MusicPreference = "Audio.Music";
        private const string SfxPreference = "Audio.SFX";

        private const float MinimumDecibels = -80f;
        
        public float MasterVolume { get; private set; }
        public float MusicVolume { get; private set; }
        public float SfxVolume { get; private set; }

        private void Awake()
        {
            SetMasterVolume(PlayerPrefs.GetFloat(MasterPreference, 1f));
            SetMusicVolume(PlayerPrefs.GetFloat(MusicPreference, 1f));
            SetSfxVolume(PlayerPrefs.GetFloat(SfxPreference, 1f));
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
