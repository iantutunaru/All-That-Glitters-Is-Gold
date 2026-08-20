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
        [SerializeField] private GameObject mainContainer;
        [SerializeField] private GameObject audioOptionsContainer;
        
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

        public void ShowAudioOptions()
        {
            mainContainer.SetActive(false);
            audioOptionsContainer.SetActive(true);
        }

        public void ShowPauseMenu()
        {
            audioOptionsContainer.SetActive(false);
            mainContainer.SetActive(true);
        }
        
        public void OpenPauseMenu()
        {
            if (!gameFlow.Pause())
                return;

            ShowPauseMenu();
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
        public void ReturnToMainMenu() => gameFlow.ReturnToMainMenu();
    }
}
