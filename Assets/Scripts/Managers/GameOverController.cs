using Player;
using Progress;
using UnityEngine;
using UnityEngine.UI;

namespace Managers
{
    public class GameOverController : MonoBehaviour
    {
        [Header("Manager references")]
        [SerializeField] private GameFlowManager gameFlow;
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private PlayerProgress playerProgress;
        
        [Header("Player references")]
        [SerializeField] private PlayerHealth playerHealth;
        
        [Header("UI references")]
        [SerializeField] private GameObject gameOverUI; 
        [SerializeField] private Button tryAgainButton;
        [SerializeField] private Button exitButton;

        [Header("Audio")]
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private AudioClip gameOverSound;
        
        [Range(0f, 1f)] 
        [SerializeField] private float gameOverVolume = 0.8f;
        
        private bool _scoreBanked;
        
        private void OnEnable()
        {
            playerHealth.Died += ShowGameOver;
        }

        private void OnDisable()
        {
            playerHealth.Died -= ShowGameOver;
        }

        private void ShowGameOver()
        {
            gameFlow.EnterGameOver();
            BankRunScore();
            
            gameOverUI.SetActive(true);
            audioManager.PlaySfx(gameOverSound, gameOverVolume);
            tryAgainButton.Select();
        }

        private void BankRunScore()
        {
            if (_scoreBanked)
            {
                return;
            }
            
            _scoreBanked = true;
            playerProgress.AddCurrency(scoreManager.CurrentScore);
        }
    }
}
