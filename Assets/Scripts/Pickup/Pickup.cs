using UnityEngine;

namespace Pickup
{
    public abstract class Pickup : MonoBehaviour
    {
        [SerializeField] private float floatSpeed = 0.5f;
        [SerializeField] private float rotationSpeed = 0.5f;

        private float _floatDuration;
        private Vector3 _floatDirection;

        private const string PlayerString = "Player";
        
        private void Awake()
        {
            _floatDuration = 0f;
            _floatDirection = Vector3.up;
        }

        private void Update()
        {
            if (_floatDuration > 0.5f)
            {
                if (_floatDirection == Vector3.up)
                {
                    _floatDirection = Vector3.down;
                }
                else
                {
                    _floatDirection = Vector3.up;
                }
                
                _floatDuration = 0f;
            }

            _floatDuration  += Time.deltaTime;
            
            transform.Translate(_floatDirection * floatSpeed * Time.deltaTime);
            transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
        }
        
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(PlayerString))
            {
                // Pick Up
                Destroy(gameObject);
            }
        }
        
        protected abstract void OnPickup();
    }
}
