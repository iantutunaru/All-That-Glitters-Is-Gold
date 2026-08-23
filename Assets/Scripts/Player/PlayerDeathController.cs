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

        [Header("Timing")] 
        [Min(0f)] 
        [SerializeField] private float finalPoseDelay = 0.2f;

        private AnimatorUpdateMode _previousUpdateMode;
        private Coroutine _finishRoutine;
        private bool _deathStarted;

        private void Awake()
        {
            playerHealth ??= GetComponent<PlayerHealth>();
            playerMovement ??= GetComponent<PlayerMovement>();
            playerInput ??= GetComponent<PlayerInput>();
            playerAnimator ??= GetComponent<Animator>();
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
            if (_deathStarted || !gameFlow.EnterDying())
            {
                return;
            }
            
            _deathStarted = true;
            
            playerInput.DeactivateInput();
            playerMovement.LockForDeath();
            
            _previousUpdateMode = playerAnimator.updateMode;
            playerAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
            
            playerAnimator.ResetTrigger(StumbleHash);
            playerAnimator.SetTrigger(DeathHash);
        }
        
        public void OnDeathAnimationFinished()
        {
            if (!_deathStarted || _finishRoutine != null)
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
