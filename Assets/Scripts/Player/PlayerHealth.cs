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
    
        public int CurrentHealth { get; private set; }
        public int MaxHealth => maxHealth;
        public event Action<int> Damaged;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }
    
        public void TakeDamage(int damage)
        {
            if (damage <= 0 || CurrentHealth <= 0)
            {
                return;
            }
            
            int previousHealth = CurrentHealth;
            CurrentHealth = Mathf.Max(CurrentHealth - damage, 0);

            int appliedDamage = previousHealth - CurrentHealth;
            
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
        
            CurrentHealth = newHealth;
            HealthChanged?.Invoke(CurrentHealth);
        }
    }
}
