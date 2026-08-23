using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Managers
{
    public enum GameState
    {
        Playing,
        Paused,
        Dying,
        GameOver
    }
    
    public class GameFlowManager : MonoBehaviour
    {
        private const string MainMenuScene = "00 - Main Menu";
        
        public GameState State { get; private set; } = GameState.Playing;
        
        public event Action<GameState> StateChanged;
        
        public bool Pause()
        {
            if (State != GameState.Playing)
            {
                return false;
            }
            
            State = GameState.Paused;
            Time.timeScale = 0f;
            StateChanged?.Invoke(State);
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
            StateChanged?.Invoke(State);
            return true;
        }

        public bool EnterDying()
        {
            if (State != GameState.Playing)
            {
                return false;
            }
            
            State = GameState.Dying;
            Time.timeScale = 0f;
            StateChanged?.Invoke(State);
            
            return true;
        }

        public void EnterGameOver()
        {
            State = GameState.GameOver;
            StateChanged?.Invoke(State);
            Time.timeScale = 0f;
        }
        
        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(MainMenuScene);
        }
    }
}
