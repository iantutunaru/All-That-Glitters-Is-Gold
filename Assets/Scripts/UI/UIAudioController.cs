using Managers;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class UIAudioController : MonoBehaviour
    {
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private AudioClip clickSound;
        
        [Range(0f, 1f)] 
        [SerializeField] private float clickVolume;
        
        [SerializeField] private Button[] buttons;

        private void OnEnable()
        {
            foreach (Button button in buttons)
            {
                if (button != null)
                {
                    button.onClick.AddListener(PlayClick);
                }
            }
        }

        private void OnDisable()
        {
            foreach (Button button in buttons)
            {
                if (button != null)
                {
                    button.onClick.RemoveListener(PlayClick);
                }
            }
        }
        
        private void PlayClick()
        {
            audioManager.PlayUI(clickSound, clickVolume);
        }
    }
}
