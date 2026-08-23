using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Managers;

namespace Player
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovement : MonoBehaviour
    {
        public event Action JumpStarted;
        public event Action Landed;
        public event Action SlideStarted;
        
        [Header("Lane Movement")] 
        [Range(0.1f, 10.0f)] 
        [SerializeField] private float moveSpeed = 2f;

        [Min(1)] 
        [SerializeField] private int numOfLanes = 3;

        [Min(0.1f)] 
        [SerializeField] private float laneWidth = 4f;

        [Tooltip("The world-space X position around which the lanes are centred.")] 
        [SerializeField] private float laneCentreX = 0f;

        [Header("References")] 
        [SerializeField] private Rigidbody rigidBody;
        [SerializeField] private Transform playerVisual;
        [SerializeField] private CapsuleCollider bodyCollider;
        [SerializeField] private Animator playerAnimator;
        [SerializeField] private RunSpeedController runSpeed;
        
        [Header("Jump")] 
        [SerializeField] private float jumpHeight = 2f;
        [SerializeField] private float jumpDuration = 0.75f;

        [Header("Duck")] 
        [SerializeField] private float duckHeight = 1f;
        [SerializeField] private float duckDuration = 0.65f;

        private enum VerticalState
        {
            Grounded,
            Jumping,
            Ducking
        }
        
        private static readonly int IsJumpingHash = Animator.StringToHash("isJumping");
        private static readonly int IsSlidingHash = Animator.StringToHash("isSliding");
        private static readonly int RunSpeedHash = Animator.StringToHash("runSpeedMultiplier");
        private static readonly int StrafeLeftHash = Animator.StringToHash("strafeLeft");
        private static readonly int StrafeRightHash = Animator.StringToHash("strafeRight");
        
        private VerticalState _verticalState;
        private float _groundY;
        private float _jumpTime;
        private float _duckTime;

        private float _standingHeight;
        private Vector3 _standingCenter;
        private Vector3 _standingVisualScale;
        private Vector3 _standingVisualPosition;

        private int _currentLane;
        private float _laneStartX;
        private float _targetLaneX;
        private float _laneProgress;
        private bool _isChangingLane;

        private void Awake()
        {
            if (rigidBody == null)
            {
                rigidBody = GetComponent<Rigidbody>();
            }

            _currentLane = numOfLanes / 2;

            SnapToLane(_currentLane);
            
            _laneStartX = rigidBody.position.x;
            _targetLaneX = rigidBody.position.x;
            _laneProgress = 1f;

            _groundY = rigidBody.position.y;

            _standingHeight = bodyCollider.height;
            _standingCenter = bodyCollider.center;
            
            _standingVisualScale = playerVisual.localScale;
            _standingVisualPosition = playerVisual.localPosition;
        }

        private void Update()
        {
            if (runSpeed == null)
            {
                return;
            }
            
            playerAnimator.SetFloat(RunSpeedHash, runSpeed.AnimationSpeedMultiplier, 0.1f, Time.deltaTime);
        }
        
        private void FixedUpdate()
        {
            Vector3 nextPosition = rigidBody.position;
            
            UpdateLaneMovement(ref nextPosition);
            UpdateVerticalMovement(ref nextPosition);
            
            rigidBody.MovePosition(nextPosition);
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.performed && _verticalState == VerticalState.Grounded)
            {
                SetVerticalState(VerticalState.Jumping);
                _jumpTime = 0f;
                JumpStarted?.Invoke();
            }
        }

        public void OnCrouch(InputAction.CallbackContext context)
        {
            if (context.performed && _verticalState == VerticalState.Grounded)
            {
                SetVerticalState(VerticalState.Ducking);
                _duckTime = 0f;
                SlideStarted?.Invoke();
                
                bodyCollider.height = duckHeight;
                bodyCollider.center = _standingCenter - Vector3.up * ((_standingHeight - duckHeight) * 0.5f);
            }
        }

        private void UpdateVerticalMovement(ref Vector3 position)
        {
            if (_verticalState == VerticalState.Jumping)
            {
                _jumpTime += Time.fixedDeltaTime;
                float progress = Mathf.Clamp01(_jumpTime / jumpDuration);
                
                position.y = _groundY + 4f * jumpHeight * progress * (1f - progress);

                if (progress >= 1f)
                {
                    position.y = _groundY;
                    SetVerticalState(VerticalState.Grounded);
                    Landed?.Invoke();
                }
            } else if (_verticalState == VerticalState.Ducking)
            {
                _duckTime += Time.fixedDeltaTime;

                if (_duckTime >= duckDuration)
                {
                    bodyCollider.height = _standingHeight;
                    bodyCollider.center = _standingCenter;
                    
                    playerVisual.localScale = _standingVisualScale;
                    playerVisual.localPosition = _standingVisualPosition;
                    
                    SetVerticalState(VerticalState.Grounded);
                }
            }
        }

        private void SetVerticalState(VerticalState state)
        {
            _verticalState = state;
            
            playerAnimator.SetBool(IsJumpingHash, state == VerticalState.Jumping);
            
            playerAnimator.SetBool(IsSlidingHash, state == VerticalState.Ducking);
        }

        public void LockForDeath()
        {
            _isChangingLane = false;
            _laneProgress = 1f;
            
            Vector3 position = rigidBody.position;
            position.y = _groundY;
            rigidBody.position = position;

            bodyCollider.height = _standingHeight;
            bodyCollider.center = _standingCenter;
            bodyCollider.enabled =  false;
            
            playerVisual.localScale = _standingVisualScale;
            playerVisual.localPosition = _standingVisualPosition;
            
            SetVerticalState(VerticalState.Grounded);
            
            enabled = false;
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            if (!context.performed) return;
            
            Vector2 input = context.ReadValue<Vector2>();
            
            HandleMovement(input);
        }

        private void HandleMovement(Vector2 input)
        {
            int movementDirection;
            
            if (input.x > 0f)
            {
                movementDirection = 1;
            }
            else if (input.x < 0f)
            {
                movementDirection = -1;
            }
            else
            {
                return;
            }
            
            int previousLane = _currentLane;
            
            _currentLane = Mathf.Clamp(_currentLane + movementDirection, 0, numOfLanes - 1);

            if (_currentLane == previousLane)
            {
                return;
            }
            
            PlayLaneChangeAnimation(movementDirection);

            _laneStartX = rigidBody.position.x;
            _targetLaneX = GetLanePosition(_currentLane);
            _laneProgress = 0f;
            _isChangingLane = true;
        }

        private void PlayLaneChangeAnimation(int direction)
        {
            if (_verticalState == VerticalState.Ducking)
            {
                return;
            }

            if (direction < 0)
            {
                playerAnimator.ResetTrigger(StrafeRightHash);
                playerAnimator.SetTrigger(StrafeLeftHash);
            }
            else
            {
                playerAnimator.ResetTrigger(StrafeLeftHash);
                playerAnimator.SetTrigger(StrafeRightHash);
            }
        }

        private void UpdateLaneMovement(ref Vector3 position)
        {
            if (!_isChangingLane) return;
            
            _laneProgress += Time.fixedDeltaTime * moveSpeed;

            float progress = Mathf.Clamp01(_laneProgress);
            
            position.x = Mathf.Lerp(_laneStartX, _targetLaneX, progress);

            if (progress >= 1f)
            {
                position.x = _targetLaneX;
                _isChangingLane = false;
            }
        }
        
        private float GetLanePosition(int laneIndex)
        {
            float centreIndex = (numOfLanes - 1) / 2f;
            float distanceFromCentre = laneIndex -  centreIndex;
            float horizontalOffset = distanceFromCentre * laneWidth;
            
            return laneCentreX + horizontalOffset;
        }

        private void SnapToLane(int laneIndex)
        {
            Vector3 position = rigidBody.position;
            position.x = GetLanePosition(laneIndex);
            
            rigidBody.position = position;
        }

        private void OnValidate()
        {
            numOfLanes = Mathf.Max(1, numOfLanes);
            laneWidth = Mathf.Max(0.1f, laneWidth);
            moveSpeed = Mathf.Max(0.1f, moveSpeed);
        }

        private void OnDrawGizmosSelected()
        {
            if (numOfLanes < 1 || laneWidth <= 0f)
            {
                return;
            }
            
            const float gizmoLength = 20f;

            for (int laneIndex = 0; laneIndex < numOfLanes; laneIndex++)
            {
                float laneX = GetLanePosition(laneIndex);

                Vector3 lineStart = new Vector3(
                    laneX,
                    transform.position.y,
                    transform.position.z - gizmoLength / 2f
                );

                Vector3 lineEnd = new Vector3(
                    laneX,
                    transform.position.y,
                    transform.position.z + gizmoLength / 2f
                );

                Gizmos.DrawLine(lineStart, lineEnd);
            }
        }
    }
}