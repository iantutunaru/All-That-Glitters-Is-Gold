using Managers;
using UnityEngine;

namespace Player
{
    public class PlayerAudioController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private PlayerMovement playerMovement;
        
        [Header("Audio Clips")]
        [SerializeField] private AudioClip damageSound;
        [SerializeField] private AudioClip healSound;
        [SerializeField] private AudioClip jumpSound;
        [SerializeField] private AudioClip landingSound;
        [SerializeField] private AudioClip slideSound;
        
        [Header("Volumes")]
        [Range(0f, 1f)] 
        [SerializeField] private float damageVolume = 0.5f;
        [Range(0f, 1f)]
        [SerializeField] private float healVolume = 0.7f;
        [Range(0f, 1f)]
        [SerializeField] private float jumpVolume = 0.5f;
        [Range(0f, 1f)]
        [SerializeField] private float landingVolume = 0.6f;
        [Range(0f, 1f)]
        [SerializeField] private float slideVolume = 0.5f;
        
        private void OnEnable()
        {
            playerHealth.Damaged += PlayDamageSound;
            playerHealth.Healed += PlayHealSound;
            playerMovement.JumpStarted += PlayJumpSound;
            playerMovement.Landed += PlayLandingSound;
            playerMovement.SlideStarted += PlaySlideSound;
        }

        private void OnDisable()
        {
            playerHealth.Damaged -= PlayDamageSound;
            playerHealth.Healed -= PlayHealSound;
            playerMovement.JumpStarted -= PlayJumpSound;
            playerMovement.Landed -= PlayLandingSound;
            playerMovement.SlideStarted -= PlaySlideSound;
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

        private void PlayJumpSound()
        {
            audioManager.PlaySfx(jumpSound, jumpVolume);
        }

        private void PlayLandingSound()
        {
            audioManager.PlaySfx(landingSound, landingVolume);
        }

        private void PlaySlideSound()
        {
            audioManager.PlaySfx(slideSound, slideVolume);
        }
    }
}
