using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class GameUI : MonoBehaviour
    {
        [Header("Score")] 
        [SerializeField] private TMP_Text scoreText;

        [Header("Health")] 
        [SerializeField] private Image[] healthIcons;
        [SerializeField] private Sprite fullHealthSprite;
        [SerializeField] private Sprite emptyHealthSprite;
        
        public void SetScore(int score)
        {
            scoreText.SetText("{0:000000}", Mathf.Max(0, score));
        }

        public void SetHealth(int currentHealth)
        {
            int clampedHealth = Mathf.Clamp(currentHealth, 0, healthIcons.Length);

            for (int i = 0; i < healthIcons.Length; i++)
            {
                healthIcons[i].sprite = i < clampedHealth ? fullHealthSprite : emptyHealthSprite;
            }
        }
    }
}
