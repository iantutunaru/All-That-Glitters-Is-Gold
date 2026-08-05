using System;
using UnityEngine;

namespace Managers
{
    public class ScoreManager : MonoBehaviour
    {
        public event Action<int> ScoreChanged;
        
        public int CurrentScore { get; private set; }
        
        public void AddScore(int score)
        {
            if (score <= 0)
            {
                return;
            }
            
            CurrentScore += score;
            ScoreChanged?.Invoke(CurrentScore);
        }

        public void ResetScore()
        {
            CurrentScore = 0;
            ScoreChanged?.Invoke(CurrentScore);
        }
    }
}
