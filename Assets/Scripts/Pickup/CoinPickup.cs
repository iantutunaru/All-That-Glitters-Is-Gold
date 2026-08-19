using Managers;
using UnityEngine;

namespace Pickup
{
    public class CoinPickup : Pickup
    {
        [Min(1)] 
        [SerializeField] private int scoreValue = 1;
        [SerializeField] private AudioClip pickupSound;
        
        private ScoreManager _scoreManager;
        private AudioManager _audioManager;

        public void Initialize(ScoreManager scoreManager, AudioManager audioManager)
        {
            _scoreManager = scoreManager;
            _audioManager = audioManager;
        }
        
        protected override void OnPickup(GameObject collector)
        {
            if (_scoreManager == null)
            {
                Debug.LogError($"{nameof(CoinPickup)} has not received a Score Manager.", this);
                
                return;
            }
            
            _scoreManager.AddScore(scoreValue);

            if (_audioManager != null)
            {
                _audioManager.PlaySfx(pickupSound);
            }
        }
    }
}
