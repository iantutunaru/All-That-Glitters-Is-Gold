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

        private void Restart() => gameFlow.Restart();

        private void Exit() => gameFlow.Exit();
    }
}
