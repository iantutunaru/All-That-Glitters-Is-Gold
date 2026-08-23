using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(PlayerHealth))]
    [RequireComponent(typeof(Animator))]
    public class PlayerDamageAnimation : MonoBehaviour
    {
        private static readonly int StumbleHash = Animator.StringToHash("stumble");
        
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private Animator playerAnimator;

        private void Awake()
        {
            if (playerHealth == null)
            {
                playerHealth = GetComponent<PlayerHealth>();
            }

            if (playerAnimator == null)
            {
                playerAnimator = GetComponent<Animator>();
            }
        }

        private void OnEnable()
        {
            playerHealth.Damaged += PlayStumble;
        }

        private void OnDisable()
        {
            playerHealth.Damaged -= PlayStumble;
        }

        private void PlayStumble(int appliedDamage)
        {
            if (appliedDamage <= 0 || playerHealth.CurrentHealth <= 0)
            {
                return;
            }
            
            playerAnimator.ResetTrigger(StumbleHash);
            playerAnimator.SetTrigger(StumbleHash);
        }
    }
}
