using Managers;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class AudioOptionsController : MonoBehaviour
    {
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private Slider masterSlider;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;

        private void OnEnable()
        {
            masterSlider.SetValueWithoutNotify(audioManager.MasterVolume);
            musicSlider.SetValueWithoutNotify(audioManager.MusicVolume);
            sfxSlider.SetValueWithoutNotify(audioManager.SfxVolume);
            
            masterSlider.onValueChanged.AddListener(audioManager.SetMasterVolume);
            
            musicSlider.onValueChanged.AddListener(audioManager.SetMusicVolume);
            
            sfxSlider.onValueChanged.AddListener(audioManager.SetSfxVolume);
        }

        private void OnDisable()
        {
            masterSlider.onValueChanged.RemoveListener(audioManager.SetMasterVolume);
            
            musicSlider.onValueChanged.RemoveListener(audioManager.SetMusicVolume);
            
            sfxSlider.onValueChanged.RemoveListener(audioManager.SetSfxVolume);
            
            audioManager.SaveSettings();
        }
        
    }
}
