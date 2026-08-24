using Managers;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerInputController : MonoBehaviour
    {
        [SerializeField] private GameFlowManager gameFlow;
        [SerializeField] private PlayerMovement playerMovement;
        
        private bool CanControl => gameFlow != null && gameFlow.State == GameState.Playing;

        public bool TryMoveLeft()
        {
            return CanControl && playerMovement.TryMoveLeft();
        }
        
        public bool TryMoveRight()
        {
            return CanControl && playerMovement.TryMoveRight();
        }

        public bool TryJump()
        {
            return CanControl && playerMovement.TryJump();
        }
        
        public bool TrySlide()
        {
            return CanControl && playerMovement.TrySlide();
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            if (!context.performed || !CanControl)
            {
                return;
            }
            
            float horizontalInput = context.ReadValue<Vector2>().x;

            if (horizontalInput < 0f)
            {
                TryMoveLeft();
            } else if (horizontalInput > 0f)
            {
                TryMoveRight();
            }
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                TryJump();
            }
        }

        public void OnCrouch(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                TrySlide();
            }
        }
    }
}
