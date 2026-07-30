using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private GameObject[] chunks;
    [SerializeField] private int chunkLength;
    [SerializeField] private int levelLength;
    
    private int _chunkCount;
    private float _chunkLength;
    private Vector3 _chunkSpawnPosition;
    private List<GameObject> _chunks;

    private void Awake()
    {
        _chunkCount = 0;
        _chunkLength = chunks[0].transform.lossyScale.z;
        _chunks = new List<GameObject>();
        
        _chunkSpawnPosition = transform.position;
        
        for (int i = 0; i < levelLength; i++)
        {
            SpawnChunk();
        }
    }

    private void FixedUpdate()
    {
        if (_chunkCount < levelLength)
        {
            SpawnChunk();
        }
    }

    private void SpawnChunk()
    {
        if (_chunkCount != 0)
        {
            _chunkSpawnPosition.z = _chunks.Last().GameObject().transform.position.z + _chunkLength;
        }
        
        Chunk newChunk = Instantiate(chunks[0], _chunkSpawnPosition, Quaternion.identity).GetComponent<Chunk>();
        _chunks.Add(newChunk.GameObject());
        newChunk.Init(this);
        _chunkCount++;
    }

    public void ChunkDestroyed()
    {
        _chunkCount--;
    }
}
