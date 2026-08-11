using UnityEngine;

namespace Pickup
{
    public abstract class Pickup : MonoBehaviour
    {
        [Header("Visual Reference")]
        [Tooltip("The model that floats and rotates. Preferably a child of this object.")]
        [SerializeField] private Transform visual;

        [Header("Floating")] 
        [Min(0f)] 
        [SerializeField] private float bobHeight = 0.25f;
        [Min(0f)] 
        [Tooltip("Number of complete up-and-down movements per second.")] 
        [SerializeField] private float bobFrequency = 1f;
        [SerializeField] private bool randomizeAnimationPhase = true;

        [Header("Rotation")] 
        [Tooltip("Rotation speed in degrees per second.")] 
        [SerializeField] private float rotationSpeed = 90f;
        
        private const string PlayerTag = "Player";
        
        private Vector3 _startingLocalPosition;
        private Quaternion _startingLocalRotation;

        private float _animationTime;
        private float _animationPhase;
        private bool _hasBeenCollected;

        protected virtual void Awake()
        {
            if (visual == null)
            {
                visual = transform;
            }
            
            _startingLocalPosition = visual.localPosition;
            _startingLocalRotation = visual.localRotation;
        }

        protected virtual void OnEnable()
        {
            _hasBeenCollected = false;
            _animationTime = 0f;
            
            visual.localPosition = _startingLocalPosition;
            visual.localRotation = _startingLocalRotation;
            
            _animationPhase = randomizeAnimationPhase ? Random.Range(0f, Mathf.PI * 2f) : 0f;
        }

        private void Update()
        {
            AnimateVisual();
        }

        private void AnimateVisual()
        {
            _animationTime += Time.deltaTime;
            
            float bobAngle = _animationTime * bobFrequency * Mathf.PI * 2f + _animationPhase;
            
            float verticalOffset = Mathf.Sin(bobAngle) * bobHeight;
            
            visual.localPosition = _startingLocalPosition + Vector3.up * verticalOffset;

            float rotationAngle = _animationTime * rotationSpeed;
            
            visual.localRotation = _startingLocalRotation * Quaternion.Euler(0f, rotationAngle, 0f);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_hasBeenCollected)
            {
                return;
            }
            
            if (!other.CompareTag(PlayerTag))
            {
                return;
            }
            
            Collect(other.gameObject);
        }

        private void Collect(GameObject collector)
        {
            _hasBeenCollected = true;
            
            OnPickup(collector);
            RemovePickup();
        }
        
        protected abstract void OnPickup(GameObject collector);

        protected virtual void RemovePickup()
        {
            gameObject.SetActive(false);
        }
    }
}
