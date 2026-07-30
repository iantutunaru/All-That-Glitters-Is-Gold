using UnityEngine;

public class Chunk : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float destroyThreshold = -10f;

    private void FixedUpdate()
    {
        
        transform.Translate(0, 0, moveSpeed * Time.fixedDeltaTime * -1);

        if (transform.position.z < destroyThreshold)
        {
            Destroy(gameObject);
        }
    }
}
