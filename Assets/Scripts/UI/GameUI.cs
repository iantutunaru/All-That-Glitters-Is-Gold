using System;
using Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class GameUI : MonoBehaviour
    {
        [Header("Player")]
        [SerializeField] private PlayerHealth playerHealth;
        
        [Header("Manager References")]
        [SerializeField] private Managers.ScoreManager scoreManager;
        
        [Header("Score")] 
        [SerializeField] private TMP_Text scoreText;

        [Header("Health")] 
        [SerializeField] private Image[] healthIcons;
        [SerializeField] private Sprite fullHealthSprite;
        [SerializeField] private Sprite emptyHealthSprite;

        private void OnEnable()
        {
            if (playerHealth == null)
            {
                Debug.LogError($"{nameof(GameUI)} is missing its PlayerHealth reference.", this);
                
                return;
            }
            
            playerHealth.HealthChanged += SetHealth;
            scoreManager.ScoreChanged += SetScore;
        }

        private void Start()
        {
            SetHealth(playerHealth.CurrentHealth);
            SetScore(scoreManager.CurrentScore);
        }

        private void OnDisable()
        {
            if (playerHealth != null)
            {
                playerHealth.HealthChanged -= SetHealth;
            }
            
            if (scoreManager != null)
            {
                scoreManager.ScoreChanged -= SetScore;
            }
        }
        
        public void SetScore(int score)
        {
            scoreText.SetText("{0:0000}", Mathf.Max(0, score));
        }

        public void SetHealth(int currentHealth)
        {
            Debug.Log($"{nameof(GameUI)}: {currentHealth} / {healthIcons.Length}");
            
            
            int clampedHealth = Mathf.Clamp(currentHealth, 0, healthIcons.Length);

            for (int i = 0; i < healthIcons.Length; i++)
            {
                healthIcons[i].sprite = i < clampedHealth ? fullHealthSprite : emptyHealthSprite;
            }
        }
    }
}
