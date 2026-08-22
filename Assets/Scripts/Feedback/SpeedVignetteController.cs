using Managers;
using UnityEngine;

namespace Feedback
{
    public class SpeedVignetteController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RunSpeedController runSpeed;
        [SerializeField] private ParticleSystem speedEffect;
        
        [Header("Visibility")]
        [Range(0f, 1f)]
        [SerializeField] private float visibilityThreshold = 0.35f;
        
        [Range(0f, 1f)]
        [SerializeField] private float maximumOpacity = 0.25f;
        
        [SerializeField] private Color effectColor = Color.white;

        [Header("Particles")]
        [Min(0f)]
        [SerializeField] private float maximumEmissionRate = 8f;
        
        [Min(0f)]
        [SerializeField] private float minimumSimulationSpeed = 0.6f;
        
        [Min(0f)]
        [SerializeField] private float maximumSimulationSpeed = 1.8f;
        
        [Header("Response")]
        [SerializeField] private float responseSpeed = 4f;

        private ParticleSystem.MainModule _main;
        private ParticleSystem.EmissionModule _emission;
        private float _currentIntensity;

        private void Awake()
        {
            CacheParticleModules();
        }

        private void LateUpdate()
        {
            UpdateIntensity();
            ApplyParticleSettings();
        }

        private void OnEnable()
        {
            ResetEffect();
            speedEffect.Play();
        }

        private void OnDisable()
        {
            ResetEffect();
        }

        private void CacheParticleModules()
        {
            _main = speedEffect.main;
            _emission = speedEffect.emission;
        }

        private void ResetEffect()
        {
            _currentIntensity = 0f;
            ApplyParticleSettings();
            
            speedEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void UpdateIntensity()
        {
            float targetIntensity = CalculateTargetIntensity();
            
            _currentIntensity = Mathf.MoveTowards(_currentIntensity, targetIntensity, responseSpeed * Time.deltaTime);
        }
        
        private float CalculateTargetIntensity()
        {
            float visibleProgress = Mathf.InverseLerp(visibilityThreshold, 1f, runSpeed.NormalizedSpeed);
            
            return Mathf.SmoothStep(0f, 1f, visibleProgress);
        }
        
        private void ApplyParticleSettings()
        {
            _emission.rateOverTime = maximumEmissionRate * _currentIntensity;
            
            _main.simulationSpeed = Mathf.Lerp(minimumSimulationSpeed, maximumSimulationSpeed, _currentIntensity);
            
            Color currentColor = effectColor;
            currentColor.a = maximumOpacity * _currentIntensity;
            _main.startColor = currentColor;
        }
    }
}
