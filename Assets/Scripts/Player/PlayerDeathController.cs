using System.Collections;
using Managers;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    [RequireComponent(typeof(PlayerHealth))]
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(PlayerInput))]
    [RequireComponent(typeof(Animator))]
    public class PlayerDeathController : MonoBehaviour
    {
        private static readonly int DeathHash =  Animator.StringToHash("death");
        private static readonly int StumbleHash =  Animator.StringToHash("stumble");

        [Header("References")] 
        [SerializeField] private GameFlowManager gameFlow;
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private PlayerInput playerInput;
        [SerializeField] private Animator playerAnimator;
        [SerializeField] private Rigidbody rigidBody;

        [Header("Timing")] 
        [Min(0f)] 
        [SerializeField] private float finalPoseDelay = 0.2f;

        [Min(0.1f)] 
        [SerializeField] private float fallAcceleration = 18f;

        private AnimatorUpdateMode _previousUpdateMode;
        private Coroutine _finishRoutine;
        private bool _deathStarted;
        private bool _animationFinished;
        private bool _reachedGround;

        private void Awake()
        {
            playerHealth ??= GetComponent<PlayerHealth>();
            playerMovement ??= GetComponent<PlayerMovement>();
            playerInput ??= GetComponent<PlayerInput>();
            playerAnimator ??= GetComponent<Animator>();
            rigidBody ??= GetComponent<Rigidbody>();
        }

        private void OnEnable()
        {
            playerHealth.Died += HandleDeath;
        }

        private void OnDisable()
        {
            playerHealth.Died -= HandleDeath;
        }
        
        private void HandleDeath()
        {
            if (_deathStarted || gameFlow.State != GameState.Playing)
            {
                return;
            }
            
            _deathStarted = true;
            
            playerInput.DeactivateInput();
            playerMovement.LockForDeath();

            if (!gameFlow.EnterDying())
            {
                return;
            }
            
            _previousUpdateMode = playerAnimator.updateMode;
            playerAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
            
            playerAnimator.ResetTrigger(StumbleHash);
            playerAnimator.SetTrigger(DeathHash);

            rigidBody.interpolation = RigidbodyInterpolation.None;
            StartCoroutine(FallToGround());
        }
        
        public void OnDeathAnimationFinished()
        {
            _animationFinished = true;
            TryFinishDeathSequence();
        }

        private IEnumerator FallToGround()
        {
            float fallSpeed = 0f;

            while (rigidBody.position.y > playerMovement.GroundY + 0.001f)
            {
                float deltaTime = Time.unscaledDeltaTime;
                fallSpeed += fallAcceleration * deltaTime;
                
                Vector3 position = rigidBody.position;
                position.y = Mathf.Max(playerMovement.GroundY, position.y - fallSpeed * deltaTime);
                
                rigidBody.position = position;
                transform.position = position;
                
                yield return null;
            }
            
            Vector3 groundedPosition = rigidBody.position;
            groundedPosition.y = playerMovement.GroundY;
            
            rigidBody.position = groundedPosition;
            transform.position = groundedPosition;
            
            _reachedGround = true;
            TryFinishDeathSequence();
        }

        private void TryFinishDeathSequence()
        {
            if (!_animationFinished || !_reachedGround || _finishRoutine != null)
            {
                return;
            }
            
            _finishRoutine = StartCoroutine(FinishDeathSequence());
        }
        
        private IEnumerator FinishDeathSequence()
        {
            yield return new WaitForSecondsRealtime(finalPoseDelay);
            
            playerAnimator.updateMode = _previousUpdateMode;
            gameFlow.EnterGameOver();
        }
    }
}
