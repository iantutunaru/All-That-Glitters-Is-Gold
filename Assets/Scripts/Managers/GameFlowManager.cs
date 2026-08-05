using UnityEngine;
using UnityEngine.SceneManagement;

namespace Managers
{
    public enum GameState { Playing, Paused, GameOver }
    
    public class GameFlowManager : MonoBehaviour
    {
        public GameState State { get; private set; } = GameState.Playing;
        
        public bool Pause()
        {
            if (State != GameState.Playing)
            {
                return false;
            }
            
            State = GameState.Paused;
            Time.timeScale = 0f;
            return true;
        }

        public bool Resume()
        {
            if (State != GameState.Paused)
            {
                return false;
            }
            
            State = GameState.Playing;
            Time.timeScale = 1f;
            return true;
        }

        public void EnterGameOver()
        {
            State = GameState.GameOver;
            Time.timeScale = 0f;
        }
        
        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void Exit()
        {
            Time.timeScale = 1f;
            Application.Quit();
        }
    }
}
