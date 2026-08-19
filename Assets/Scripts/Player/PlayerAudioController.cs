using Managers;
using UnityEngine;

namespace Player
{
    public class PlayerAudioController : MonoBehaviour
    {
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private AudioClip damageSound;

        [Range(0f, 1f)] 
        [SerializeField] private float damageVolume = 0.5f;
        
        private void OnEnable()
        {
            playerHealth.Damaged += PlayDamageSound;
        }

        private void OnDisable()
        {
            playerHealth.Damaged -= PlayDamageSound;
        }
        
        private void PlayDamageSound(int damage)
        {
            if (playerHealth.CurrentHealth <= 0)
            {
                return;
            }
            
            audioManager.PlaySfx(damageSound, damageVolume);
        }
    }
}
