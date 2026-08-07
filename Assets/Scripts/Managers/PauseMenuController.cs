using UnityEngine;
using UnityEngine.UI;

namespace Managers
{
    public class PauseMenuController : MonoBehaviour
    {
        [SerializeField] private GameFlowManager gameFlow;
        
        [Header("UI references")]
        [SerializeField] private GameObject pauseMenu;
        [SerializeField] private Button resumeButton;
        
        public void TogglePause()
        {
            switch (gameFlow.State)
            {
                case GameState.Playing:
                    OpenPauseMenu();
                    break;

                case GameState.Paused:
                    Resume();
                    break;
            }
        }
        
        public void OpenPauseMenu()
        {
            if (!gameFlow.Pause())
                return;

            pauseMenu.SetActive(true);
            resumeButton.Select();
        }
        
        public void Resume()
        {
            if (!gameFlow.Resume())
                return;

            pauseMenu.SetActive(false);
        }

        public void Restart() => gameFlow.Restart();
        public void Exit() => gameFlow.Exit();
    }
}
