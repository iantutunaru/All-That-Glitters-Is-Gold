using UnityEngine;

public class Chunk : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float destroyThreshold = -10f;

    private LevelManager _levelManager;
    
    private void Update()
    {
        transform.Translate(0, 0, moveSpeed * Time.deltaTime * -1);

        if (transform.position.z < destroyThreshold)
        {
            _levelManager.ChunkDestroyed(this);
            Destroy(gameObject);
        }
    }

    public void Init(LevelManager levelManager)
    {
        _levelManager = levelManager;
    }
}
