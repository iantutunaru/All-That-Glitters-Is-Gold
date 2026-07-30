using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerMovement : MonoBehaviour
    {
        [Range(0.1f, 10.0f)]
        [SerializeField] private float moveSpeed = 2f;
        
        [Min(1)]
        [SerializeField] private int numOfLanes = 3;
        
        [Min(0.1f)]
        [SerializeField] private float laneWidth = 4f;
        
        [SerializeField] private Rigidbody rigidBody;
        
        private Vector2 _targetPosition;
        private Vector3 _newPosition;
        private IEnumerator _step;

        private float _minLanePosition = 0f;
        private float _centerPosition = 0f;
        private float _maxLanePosition = 0f;

        private void Awake()
        {
            _targetPosition = transform.position;
            
            for (int i = 0; i < numOfLanes; i++)
            {
                _maxLanePosition += laneWidth;
            }
            
            _minLanePosition = _maxLanePosition * -1;
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            HandleMovement(context.ReadValue<Vector2>());
        }

        private void HandleMovement(Vector2 input)
        {
            switch (input.x)
            {
                case 0:
                    return;
                case > 0:
                    // check if we are at right border
                    if (transform.position.x < _maxLanePosition && _targetPosition.x < _maxLanePosition)
                    {
                        _targetPosition.x += laneWidth;

                        if (_step != null)
                        {
                            StopCoroutine(_step);
                        }
                        
                        _step = Step(_targetPosition);
                        StartCoroutine(_step);
                    }
                    // if no, then assign target lane
                    break;
                case < 0:
                    if (transform.position.x > _minLanePosition && _targetPosition.x > _minLanePosition)
                    {
                        _targetPosition.x -= laneWidth;

                        if (_step != null)
                        {
                            StopCoroutine(_step);
                        }
                        
                        _step = Step(_targetPosition);
                        StartCoroutine(_step);
                    }
                    // step left
                    break;
            }


            // Do step
        }

        private IEnumerator Step(Vector3 targetPosition)
        {
            for (float timePassed = 0f; timePassed < 1f; timePassed += Time.deltaTime * moveSpeed)
            {
                //transform.position = Vector3.Lerp(_currentPosition, targetPosition, t);
                rigidBody.MovePosition(Vector3.Lerp(transform.position, targetPosition, timePassed));
                yield return null;
            }
            
            transform.position = targetPosition;
        }
    }
}