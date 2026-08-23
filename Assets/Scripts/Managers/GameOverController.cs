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
        
        [Header("UI references")]
        [SerializeField] private GameObject gameOverUI; 
        [SerializeField] private Button tryAgainButton;
        [SerializeField] private Button mainMenuButton;

        [Header("Audio")]
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private AudioClip gameOverSound;
        
        [Range(0f, 1f)] 
        [SerializeField] private float gameOverVolume = 0.8f;
        
        private bool _scoreBanked;
        private bool _isShown;
        
        private void OnEnable()
        {
            gameFlow.StateChanged += HandleGameStateChanged;
            HandleGameStateChanged(gameFlow.State);
        }

        private void OnDisable()
        {
            gameFlow.StateChanged -= HandleGameStateChanged;
        }

        public void TryAgain()
        {
            gameFlow.Restart();
        }

        public void ReturnToMainMenu()
        {
            gameFlow.ReturnToMainMenu();
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (state != GameState.GameOver || _isShown)
            {
                return;
            }
            
            _isShown = true;
            ShowGameOver();
        }

        private void ShowGameOver()
        {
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
            playerProgress.RecordRun(scoreManager.CurrentScore);
        }
    }
}
