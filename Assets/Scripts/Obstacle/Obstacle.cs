using Interfaces;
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
            
            IDamageable damageable = other.GetComponentInParent<IDamageable>();

            if (damageable == null)
            {
                return;
            }
            
            _hasDealtDamage = true;
            
            damageable.TakeDamage(damage);
            OnDamageDealt(other);
        }

        protected virtual void OnDamageDealt(Collider other)
        {
            
        }
    }
}
