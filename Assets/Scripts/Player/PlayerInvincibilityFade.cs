using System.Collections;
using UnityEngine;

namespace Player
{
    public class PlayerInvincibilityFade : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private Renderer[] renderers;

        [Range(0.05f, 1f)] 
        [SerializeField] private float minimumOpacity = 0.2f;

        [Min(0.05f)] 
        [SerializeField] private float fadeDuration = 0.35f;

        private MaterialPropertyBlock _propertyBlock;
        private Coroutine _fadeRoutine;

        private void Awake()
        {
            _propertyBlock =  new MaterialPropertyBlock();
        }

        private void OnEnable()
        {
            playerHealth.Damaged += HandleDamage;
        }

        private void OnDisable()
        {
            playerHealth.Damaged -= HandleDamage;

            if (_fadeRoutine != null)
            {
                StopCoroutine(_fadeRoutine);
            }
            
            SetOpacity(1f);
        }

        private void HandleDamage(int damage)
        {
            if (!playerHealth.IsInvincible)
            {
                return;
            }

            if (_fadeRoutine != null)
            {
                StopCoroutine(_fadeRoutine);
            }

            _fadeRoutine = StartCoroutine(Fade());
        }

        private IEnumerator Fade()
        {
            float elapsed = 0f;

            while (playerHealth.IsInvincible)
            {
                float progress = Mathf.PingPong(elapsed/fadeDuration, 1f);
                
                float opacity = Mathf.Lerp(1f, minimumOpacity, progress);
                
                SetOpacity(opacity);
                
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            
            SetOpacity(1f);
            _fadeRoutine =  null;
        }
        
        private void SetOpacity(float opacity)
        {
            foreach (Renderer targetRenderer in renderers)
            {
                if (targetRenderer == null)
                {
                    continue;
                }
                
                Material material = targetRenderer.sharedMaterial;
                Color color = material != null && material.HasProperty(BaseColorId) ? material.GetColor(BaseColorId) : Color.white;
                
                color.a = opacity;
                
                targetRenderer.GetPropertyBlock(_propertyBlock);
                _propertyBlock.SetColor(BaseColorId, color);
                targetRenderer.SetPropertyBlock(_propertyBlock);
            }
        }
    }
}
