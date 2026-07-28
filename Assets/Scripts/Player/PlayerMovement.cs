using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerMovement : MonoBehaviour
    {
        [Range(0.1f, 10.0f)]
        [SerializeField] private float moveSpeed = 2f;

        [SerializeField] private float leftLane = -4;
        [SerializeField] private float middleLane = 0;
        [SerializeField] private float rightLane = 4;
        
        private Vector2 _targetPosition;
        private Vector3 _currentPosition;
        private Vector3 _newPosition;

        private void OnMove(InputAction.CallbackContext context)
        {
            HandleMovement(context.ReadValue<Vector2>());
        }

        private void HandleMovement(Vector2 input)
        {
            Debug.Log($"Moving {input.x}");
            float stepOnX = 0f;

            if (input.x > 0)
            {
                if (transform.position.x < middleLane)
                {
                    stepOnX = middleLane;
                }
                else if  (transform.position.x <= rightLane)
                {
                    stepOnX = rightLane;
                }
                else
                {
                    stepOnX = rightLane;
                }
            } else if (input.x < 0)
            {
                if (transform.position.x > middleLane)
                {
                    stepOnX = middleLane;
                } else if (transform.position.x >= leftLane)
                {
                    stepOnX = leftLane;
                }
            }
            
            _currentPosition = transform.position;
            Debug.Log($"stepOnX {stepOnX}");
            _targetPosition = new Vector3(stepOnX, 0, 0);
            
            if (input.x > 0)
            {
                if (_targetPosition.x  <= rightLane)
                {
                    // Go right   
                    StopAllCoroutines();
                    StartCoroutine(Step(_targetPosition));
                }
                else
                {
                    // Continue with previous movement
                }
                
            } else if (input.x < 0)
            {
                if (_targetPosition.x >= leftLane)
                {
                    StopAllCoroutines();
                    StartCoroutine(Step(_targetPosition));
                    // Go left
                }   
            }
            else
            {
                // Stay or continue previous movement
                return;
            }
        }

        private IEnumerator Step(Vector3 targetPosition)
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / moveSpeed)
            {
                transform.position = Vector3.Lerp(_currentPosition, targetPosition, t);
                yield return null;
            }
            
            transform.position = targetPosition;
        }
    }
}