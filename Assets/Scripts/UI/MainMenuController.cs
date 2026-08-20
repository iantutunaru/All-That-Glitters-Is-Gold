using Progress;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UI
{
    public class MainMenuController : MonoBehaviour
    {
        private const string GameplayScene = "01 - Infinite Run";
        
        [Header("Data")]
        [SerializeField] private PlayerProgress playerProgress;
        [SerializeField] private TMP_Text highScoreValue;

        [Header("Panels")] 
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject audioOptionsPanel;
        [SerializeField] private GameObject controlsPanel;
        [SerializeField] private GameObject creditsPanel;
        
        [Header("Selection")]
        [SerializeField] private Button startButton;
        [SerializeField] private Button audioBackButton;
        [SerializeField] private Button controlsBackButton;
        [SerializeField] private Button creditsBackButton;

        public void Start()
        {
            highScoreValue.SetText("{0:0000}", playerProgress.BestScore);
            ShowMainMenu();
        }

        public void StartGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(GameplayScene);
        }
        
        public void ShowMainMenu()
        {
            audioOptionsPanel.SetActive(false);
            controlsPanel.SetActive(false);
            creditsPanel.SetActive(false);
            mainMenuPanel.SetActive(true);
            
            startButton.Select();
        }
        
        public void ShowAudioOptions()
        {
            mainMenuPanel.SetActive(false);
            controlsPanel.SetActive(false);
            creditsPanel.SetActive(false);
            audioOptionsPanel.SetActive(true);
            
            audioBackButton.Select();
        }
        
        public void ShowControls()
        {
            mainMenuPanel.SetActive(false);
            audioOptionsPanel.SetActive(false);
            creditsPanel.SetActive(false);
            controlsPanel.SetActive(true);
            
            controlsBackButton.Select();
        }
        
        public void ShowCredits()
        {
            mainMenuPanel.SetActive(false);
            audioOptionsPanel.SetActive(false);
            controlsPanel.SetActive(false);
            creditsPanel.SetActive(true);
            
            creditsBackButton.Select();
        }
        
    }
}
