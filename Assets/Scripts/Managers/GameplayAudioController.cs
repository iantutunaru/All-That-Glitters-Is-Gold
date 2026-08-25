using UnityEngine;
using UnityEngine.Audio;

namespace Managers
{
    public class GameplayAudioController : MonoBehaviour
    {
        [SerializeField] private GameFlowManager gameFlow;
        
        [Header("Snapshots")]
        [SerializeField] private AudioMixerSnapshot gameplaySnapshot;
        [SerializeField] private AudioMixerSnapshot pauseSnapshot;
        [SerializeField] private AudioMixerSnapshot gameOverSnapshot;

        [Min(0f)] 
        [SerializeField] private float transitionDuration = 0.25f;

        private void OnEnable()
        {
            gameFlow.StateChanged += HandleGameStateChanged;
            ApplySnapshot(gameFlow.State, 0f);
        }

        private void OnDisable()
        {
            if (gameFlow != null)
            {
                gameFlow.StateChanged -= HandleGameStateChanged;
            }
        }
        
        private void HandleGameStateChanged(GameState state)
        {
            ApplySnapshot(state, transitionDuration);
        }
        
        private void ApplySnapshot(GameState state, float duration)
        {
            AudioMixerSnapshot snapshot = state switch
            {
                GameState.Paused => pauseSnapshot,
                GameState.GameOver => gameOverSnapshot,
                _ => gameplaySnapshot
            };
            
            snapshot.TransitionTo(duration);
        }
    }
}
