using Player;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Controls
{
    public class SwipeGestureController : MonoBehaviour, IPointerDownHandler, IDragHandler ,IPointerUpHandler
    {
        [SerializeField] private PlayerInputController playerInput;

        [Header("Gesture")] 
        [Range(0.02f, 0.25f)] 
        [SerializeField] private float minimumSwipeFraction = 0.08f;

        [Min(1f)] 
        [SerializeField] private float directionBias = 1.15f;
        
        private const int NoPointer = int.MinValue;
        
        private int _pointerId = NoPointer;
        private Vector2 _startPosition;
        private bool _gestureConsumed;

        private void OnDisable()
        {
            ResetGesture();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_pointerId == NoPointer)
            {
                return;
            }
            
            _pointerId = eventData.pointerId;
            _startPosition = eventData.position;
            _gestureConsumed = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != _pointerId || _gestureConsumed)
            {
                return;
            }
            
            TryRecognizeSwipe(eventData.position);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != _pointerId)
            {
                return;
            }

            if (!_gestureConsumed)
            {
                TryRecognizeSwipe(eventData.position);
            }
            
            ResetGesture();
        }

        private void TryRecognizeSwipe(Vector2 currentPosition)
        {
            Vector2 delta = currentPosition - _startPosition;
            float threshold = Mathf.Min(Screen.width, Screen.height) * minimumSwipeFraction;

            if (delta.magnitude < threshold)
            {
                return;
            }
            
            float horizontal = Mathf.Abs(delta.x);
            float vertical = Mathf.Abs(delta.y);

            if (horizontal > vertical * directionBias)
            {
                _gestureConsumed = true;

                if (delta.x < 0f)
                {
                    playerInput.TryMoveLeft();
                }
                else
                {
                    playerInput.TryMoveRight();
                }
            } else if (vertical > horizontal * directionBias)
            {
                _gestureConsumed = true;

                if (delta.y > 0f)
                {
                    playerInput.TryJump();
                }
                else
                {
                    playerInput.TrySlide();
                }
            }
        }
        
        private void ResetGesture()
        {
            _pointerId = NoPointer;
            _gestureConsumed = false;
        }
    }
}
