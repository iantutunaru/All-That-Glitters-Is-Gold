using Player;
using Unity.Cinemachine;
using UnityEngine;

namespace Feedback
{
    public class PlayerHitFeedbackController : MonoBehaviour
    {
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private CinemachineImpulseSource impulseSource;
        
        [Min(0f)] 
        [SerializeField] private float impulseForce = 0.25f;
        
        private void OnEnable()
        {
            playerHealth.Damaged += HandleDamage;
        }

        private void OnDisable()
        {
            playerHealth.Damaged -= HandleDamage;
        }
        
        private void HandleDamage(int appliedDamage)
        {
            if (appliedDamage <= 0 || playerHealth.CurrentHealth <= 0)
            {
                return;
            }
            
            impulseSource.GenerateImpulseWithForce(impulseForce * appliedDamage);
        }
    }
}
