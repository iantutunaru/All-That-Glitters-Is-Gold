using System;
using Interfaces;
using UnityEngine;

namespace Player
{
    public class PlayerHealth : MonoBehaviour, IDamageable
    {
        public event Action<int> HealthChanged;
        public event Action Died;
    
        [Min(1)] 
        [SerializeField] private int maxHealth = 3;

        [Header("Invincibility")] 
        [Min(0f)] 
        [SerializeField]
        private float invincibilityDuration = 5f;
    
        public int CurrentHealth { get; private set; }
        public int MaxHealth => maxHealth;
        public event Action<int> Damaged;
        public event Action<int> Healed;

        private float _invincibleUntil;
        
        public bool IsInvincible => Time.time < _invincibleUntil;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }
    
        public void TakeDamage(int damage)
        {
            if (damage <= 0 || CurrentHealth <= 0 || IsInvincible)
            {
                return;
            }
            
            int previousHealth = CurrentHealth;
            CurrentHealth = Mathf.Max(CurrentHealth - damage, 0);

            int appliedDamage = previousHealth - CurrentHealth;

            if (CurrentHealth > 0)
            {
                _invincibleUntil = Time.time + invincibilityDuration;
            }
            
            Damaged?.Invoke(appliedDamage);
            HealthChanged?.Invoke(CurrentHealth);

            if (CurrentHealth == 0)
            {
                Died?.Invoke();
            }
        }

        public void Heal(int heal)
        {
            if (heal <= 0 || CurrentHealth <= 0)
            {
                return;
            }
        
            int newHealth = Mathf.Min(CurrentHealth + heal, maxHealth);

            if (newHealth == CurrentHealth)
            {
                return;
            }

            int appliedHealing = newHealth - CurrentHealth;
        
            CurrentHealth = newHealth;
            
            Healed?.Invoke(appliedHealing);
            HealthChanged?.Invoke(CurrentHealth);
        }
    }
}
