using Managers;
using UnityEngine;

namespace Player
{
    public class PlayerAudioController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private AudioManager audioManager;
        
        [Header("Audio Clips")]
        [SerializeField] private AudioClip damageSound;
        [SerializeField] private AudioClip healSound;
        
        [Header("Volumes")]
        [Range(0f, 1f)] 
        [SerializeField] private float damageVolume = 0.5f;
        [Range(0f, 1f)]
        [SerializeField] private float healVolume = 0.7f;
        
        private void OnEnable()
        {
            playerHealth.Damaged += PlayDamageSound;
            playerHealth.Healed += PlayHealSound;
        }

        private void OnDisable()
        {
            playerHealth.Damaged -= PlayDamageSound;
            playerHealth.Healed -= PlayHealSound;
        }
        
        private void PlayDamageSound(int damage)
        {
            if (playerHealth.CurrentHealth <= 0)
            {
                return;
            }
            
            audioManager.PlaySfx(damageSound, damageVolume);
        }

        private void PlayHealSound(int healing)
        {
            if (healing <= 0)
            {
                return;
            }
            
            audioManager.PlaySfx(healSound, healVolume);
        }
    }
}
