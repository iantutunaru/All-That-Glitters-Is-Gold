using Player;
using UnityEngine;
using UnityEngine.UI;

namespace Managers
{
    public class GameOverController : MonoBehaviour
    {
        [Header("Manager references")]
        [SerializeField] private GameFlowManager gameFlow;
        
        [Header("Player references")]
        [SerializeField] private PlayerHealth playerHealth;
        
        [Header("UI references")]
        [SerializeField] private GameObject gameOverUI; 
        [SerializeField] private Button tryAgainButton;
        [SerializeField] private Button exitButton;

        private void OnEnable()
        {
            playerHealth.Died += ShowGameOver;
            tryAgainButton.onClick.AddListener(Restart);
            exitButton.onClick.AddListener(Exit);
        }

        private void OnDisable()
        {
            playerHealth.Died -= ShowGameOver;
            tryAgainButton.onClick.RemoveListener(Restart);
            exitButton.onClick.RemoveListener(Exit);
        }

        private void ShowGameOver()
        {
            gameFlow.EnterGameOver();
            gameOverUI.SetActive(true);
            tryAgainButton.Select();
        }

        private void Restart() => gameFlow.Restart();

        private void Exit() => gameFlow.Exit();
    }
}
