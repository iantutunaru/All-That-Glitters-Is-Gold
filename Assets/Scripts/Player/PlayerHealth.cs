using Interfaces;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Min(1)] 
    [SerializeField] private int maxHealth = 3;
    
    private int _currentHealth;

    private void Awake()
    {
        _currentHealth = maxHealth;
    }
    
    public void TakeDamage(int amount)
    {
        if (amount <= 0)
        {
            return;
        }
        
        _currentHealth = Mathf.Max(0, _currentHealth - amount);

        Debug.Log($"Player health: {_currentHealth}");

        if (_currentHealth == 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Player died.");
    }
}
