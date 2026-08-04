using UnityEngine;

namespace Obstacle
{
    public abstract class Obstacle : MonoBehaviour
    {
        [Header("Damage")]
        [Min(0)]
        [SerializeField] private int damage = 1;

        [Tooltip("Prevents this obstacle from damaging the same player again.")] 
        [SerializeField] private bool damageOnlyOnce = true;

        private bool _hasDealtDamage;

        protected int Damage => damage;

        private void OnEnable()
        {
            _hasDealtDamage = false;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (damageOnlyOnce && _hasDealtDamage)
            {
                return;
            }
            
            //Look for IDamageable in the collider and if so then deal damage.
            
            _hasDealtDamage = true;
            
            OnDamageDealt(other);
        }

        protected virtual void OnDamageDealt(Collider other)
        {
            
        }
    }
}
