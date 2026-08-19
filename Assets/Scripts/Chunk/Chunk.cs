using Managers;
using Pickup;
using UnityEngine;

namespace Chunk
{
    public class Chunk : MonoBehaviour
    {
        [Header("Navigation")]
        [SerializeField] private LaneMask freeLanes = LaneMask.All;
        
        [Header("Connection Points")]
        [SerializeField] private Transform startPoint;
        [SerializeField] private Transform endPoint;
        
        public Transform StartPoint => startPoint;
        public Transform EndPoint => endPoint;
        public LaneMask FreeLanes => freeLanes & LaneMask.All;

        [System.Flags]
        public enum LaneMask
        {
            None = 0,
            Left = 1 << 0,
            Middle = 1 << 1,
            Right = 1 << 2,
            All = Left | Middle | Right
        }
        
        private const float MinimumForwardLength = 0.01f;
        private CoinPickup[] _coinPickups;
        private Pickup.Pickup[] _pickups;

        private void Awake()
        {
            _coinPickups = GetComponentsInChildren<CoinPickup>(true);
            _pickups = GetComponentsInChildren<Pickup.Pickup>(true);
        }

        public void PrepareForUse(ScoreManager scoreManager, AudioManager audioManager)
        {
            foreach (CoinPickup coin in _coinPickups)
            {
                coin.Initialize(scoreManager, audioManager);
                coin.gameObject.SetActive(true);
            }

            foreach (Pickup.Pickup pickup in _pickups)
            {
                pickup.gameObject.SetActive(true);
            }
        }
        
        public float ForwardLength
        {
            get {
                if (!IsConfigured)
                {
                    return 0f;
                }
                
                Vector3 startToEnd = endPoint.position - startPoint.position;
                
                return Vector3.Dot(startToEnd, startPoint.forward);
            }
        }

        public bool ExtendsForward => IsConfigured && ForwardLength > MinimumForwardLength;
        
        public bool IsConfigured => startPoint != null && endPoint != null;

        public void Move(float distance)
        {
            transform.position += Vector3.back * distance;    
        }

        public void PlaceStartAt(Vector3 targetPosition, Quaternion targetRotation)
        {
            if (!IsConfigured)
            {
                Debug.LogError($"Chunk '{name}' has not been configured correctly.",  this);
                
                return;
            }
            
            Quaternion rotationDifference = targetRotation * Quaternion.Inverse(startPoint.rotation);
            
            transform.rotation = rotationDifference * transform.rotation;
            
            Vector3 positionDifference = targetPosition - startPoint.position;
            
            transform.position += positionDifference;
        }
    }
}
