using Player;
using UnityEngine;

namespace Pickup
{
    public class HealthPickup : Pickup
    {
        [Min(1)] 
        [SerializeField] private int healValue = 1;
        
        protected override void OnPickup(GameObject collector)
        {
            PlayerHealth playerHealth = collector.GetComponentInParent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.Heal(healValue);
            }
            else
            {
                Debug.LogWarning("HealthPickup: No PlayerHealth component attached");
                return;
            }
        }
    }
}
