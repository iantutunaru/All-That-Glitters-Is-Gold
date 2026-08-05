using Managers;
using UnityEngine;

namespace Pickup
{
    public class CoinPickup : Pickup
    {
        [Min(1)] [SerializeField] private int scoreValue = 1;
        
        [SerializeField] ScoreManager _scoreManager;

        public void Initialize(ScoreManager scoreManager)
        {
            _scoreManager = scoreManager;
        }
        
        protected override void OnPickup(GameObject collector)
        {
            if (_scoreManager == null)
            {
                Debug.LogError($"{nameof(CoinPickup)} has not received a Score Manager.", this);
                
                return;
            }
            
            _scoreManager.AddScore(scoreValue);
        }
    }
}
