using Player;
using UnityEngine;

namespace Managers
{
    public class RunSpeedController : MonoBehaviour
    {
        [Header("Speed")]
        [Min(5f)]
        [SerializeField] private float startingSpeed = 5f;
        
        [Min(5f)]
        [SerializeField] private float minimumSpeed = 5f;
        
        [Min(10f)]
        [SerializeField] private float maximumSpeed = 12f;
        
        [Tooltip("Speed gained per second.")]
        [Min(0.1f)]
        [SerializeField] private float acceleration = 0.15f;
        
        [Tooltip("Speed lost for each point of damage.")]
        [Min(0.1f)]
        [SerializeField] private float damageSlowdown = 2f;

        [Header("Animation")] 
        [Range(1f, 2f)] 
        [SerializeField] private float maximumAnimationMultiplier = 1.4f;
        
        [Header("References")]
        [SerializeField] private PlayerHealth playerHealth;
        
        public float CurrentSpeed { get; private set; }
        public float NormalizedSpeed => Mathf.InverseLerp(startingSpeed, maximumSpeed, CurrentSpeed);
        
        public float AnimationSpeedMultiplier
        {
            get
            {
                float speedProgress = Mathf.InverseLerp(
                    startingSpeed,
                    maximumSpeed,
                    CurrentSpeed);
                
                return Mathf.Lerp(1f, maximumAnimationMultiplier, speedProgress);
            }
        }
        
        private void Awake()
        {
            CurrentSpeed = Mathf.Clamp(startingSpeed, minimumSpeed, maximumSpeed);
        }

        private void OnEnable()
        {
            playerHealth.Damaged += HandleDamage;
        }

        private void OnDisable()
        {
            playerHealth.Damaged -= HandleDamage;
        }

        private void Update()
        {
            CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, maximumSpeed, acceleration * Time.deltaTime);
        }

        private void HandleDamage(int damage)
        {
            CurrentSpeed = Mathf.Max(minimumSpeed, CurrentSpeed - damageSlowdown * damage);
        }
    }
}
