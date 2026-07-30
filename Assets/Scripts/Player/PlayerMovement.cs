using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovement : MonoBehaviour
    {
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
        
        private int _currentLane;
        private Coroutine _stepCoroutine;

        private void Awake()
        {
            if (rigidBody == null)
            {
                rigidBody = GetComponent<Rigidbody>();
            }
            
            _currentLane = numOfLanes / 2;

            SnapToLane(_currentLane);
        }

        private void OnDisable()
        {
            if (_stepCoroutine != null)
            {
                StopCoroutine(_stepCoroutine);
                _stepCoroutine = null;
            }
        }

        private void OnMove(InputAction.CallbackContext context)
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

            float targetX = GetLanePosition(_currentLane);
            
            if (_stepCoroutine != null)
            {
                StopCoroutine(_stepCoroutine);
            }

            _stepCoroutine = StartCoroutine((Step(targetX)));
        }
        
        private IEnumerator Step(float targetX)
        {
            float startX = rigidBody.position.x;
            float progress = 0f;

            while (progress < 1f)
            {
                progress += Time.fixedDeltaTime * moveSpeed;
                
                Vector3 nextPosition = rigidBody.position;
                
                nextPosition.x = Mathf.Lerp(startX, targetX, Mathf.Clamp01(progress));
                
                rigidBody.MovePosition(nextPosition);

                yield return new WaitForFixedUpdate();
            }
            
            Vector3 finalPosition = rigidBody.position;
            finalPosition.x = targetX;
            
            rigidBody.MovePosition(finalPosition);
            
            _stepCoroutine = null;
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