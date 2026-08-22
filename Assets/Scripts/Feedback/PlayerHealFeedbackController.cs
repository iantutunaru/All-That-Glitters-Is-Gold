using Player;
using UnityEngine;

namespace Feedback
{
    public class PlayerHealFeedbackController : MonoBehaviour
    {
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private ParticleSystem healEffect;

        private void OnEnable()
        {
            playerHealth.Healed += PlayHealEffect;
        }

        private void OnDisable()
        {
            playerHealth.Healed -= PlayHealEffect;
        }
        
        private void PlayHealEffect(int appliedHealing)
        {
            if (appliedHealing <= 0)
            {
                return;
            }    
            
            healEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            
            healEffect.Play();
        }
    }
}
