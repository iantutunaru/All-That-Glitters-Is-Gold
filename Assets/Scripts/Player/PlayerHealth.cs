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
        
            CurrentHealth = Mathf.Max(CurrentHealth - damage, 0);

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
