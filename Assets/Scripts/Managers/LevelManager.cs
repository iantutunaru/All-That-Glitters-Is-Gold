using System.Collections.Generic;
using Pickup;
using UnityEngine;
using UnityEngine.Pool;

namespace Managers
{
    public class LevelManager : MonoBehaviour
    {
        [Header("Chunk Setup")]
        [SerializeField] private Chunk.Chunk[] chunkPrefabs;

        [Min(1)] 
        [SerializeField] private int activeChunkCount = 5;
        
        [Tooltip("Optional parent for spawned chunks.")]
        [SerializeField] private Transform chunkParent;
        
        [Header("Movement")]
        [Min(0f)]
        [SerializeField] private float moveSpeed = 5f;

        [Tooltip("A chunk is removed once its End Point passes this Z position")]
        [SerializeField] private float despawnZ = -10f;
        
        [Header("References")]
        [SerializeField] private ScoreManager scoreManager;
        
        private readonly Queue<Chunk.Chunk> _activeChunks = new Queue<Chunk.Chunk>();
        private readonly Dictionary<Chunk.Chunk, ObjectPool<Chunk.Chunk>> _pools = new();
        private readonly Dictionary<Chunk.Chunk, ObjectPool<Chunk.Chunk>> _owners = new();
        
        private Chunk.Chunk _lastChunk;

        private void Awake()
        {
            if (!ValidateSetup())
            {
                enabled = false;
                return;
            }

            CreatePools();
            SpawnInitialChunks();
        }

        private void Update()
        {
            MoveChunks();
            RemovePassedChunks();
        }

        private void CreatePools()
        {
            foreach (Chunk.Chunk prefab in chunkPrefabs)
            {
                ObjectPool<Chunk.Chunk> pool = null;

                pool = new ObjectPool<Chunk.Chunk>(
                    createFunc: () =>
                    {
                        Chunk.Chunk chunk = Instantiate(prefab, chunkParent);
                        chunk.gameObject.SetActive(false);
                        _owners.Add(chunk, pool);
                        return chunk;
                    },
                    actionOnGet: null,
                    actionOnRelease: chunk => chunk.gameObject.SetActive(false),
                    actionOnDestroy: chunk =>
                    {
                        _owners.Remove(chunk);
                        Destroy(chunk.gameObject);
                    },
                    collectionCheck: true,
                    defaultCapacity: activeChunkCount,
                    maxSize: activeChunkCount + 2
                );
                
                _pools.Add(prefab, pool);
            }
        }

        private void SpawnInitialChunks()
        {
            Vector3 nextSpawnPosition = transform.position;
            Quaternion nextSpawnRotation = transform.rotation;

            for (int i = 0; i < activeChunkCount; i++)
            {
                Chunk.Chunk newChunk = SpawnChunk(nextSpawnPosition, nextSpawnRotation);

                if (newChunk == null)
                {
                    return;
                }
                
                nextSpawnPosition = newChunk.EndPoint.position;
                nextSpawnRotation = newChunk.EndPoint.rotation;
            }
        }

        private Chunk.Chunk SpawnChunk(Vector3 spawnPosition, Quaternion spawnRotation)
        {
            int randomIndex = Random.Range(0, chunkPrefabs.Length);
            Chunk.Chunk selectedPrefab = chunkPrefabs[randomIndex];

            if (!_pools.TryGetValue(selectedPrefab, out ObjectPool<Chunk.Chunk> pool))
            {
                Debug.LogError($"No pool was created for {selectedPrefab.name}", this);

                enabled = false;
                return null;
            }

            Chunk.Chunk newChunk = pool.Get();
            
            newChunk.PlaceStartAt(spawnPosition, spawnRotation);

            if (newChunk.EndPoint.position.z <= spawnPosition.z)
            {
                Debug.LogError($"Chunk '{newChunk.name}' was placed backwards. " +
                               $"Spawn Z: {spawnPosition.z}, " +
                               $"End Point Z: {newChunk.EndPoint.position.z}. " +
                               "Check its Start Point, End Point and rotation.", newChunk);

                pool.Release(newChunk);
                enabled = false;

                return null;
            }
            
            newChunk.PrepareForUse(scoreManager);
            newChunk.gameObject.SetActive(true);
            
            _activeChunks.Enqueue(newChunk);
            _lastChunk = newChunk;
            
            return newChunk;
        }

        private void MoveChunks()
        {
            float moveDistance = moveSpeed * Time.deltaTime;

            foreach (Chunk.Chunk chunk in _activeChunks)
            {
                chunk.Move(moveDistance);
            }
        }

        private void RemovePassedChunks()
        {
            if (_activeChunks.Count == 0)
            {
                return;
            }

            Chunk.Chunk oldestChunk = _activeChunks.Peek();

            if (oldestChunk.EndPoint.position.z > despawnZ)
            {
                return;
            }
            
            ReplaceOldestChunk();
        }

        private void ReplaceOldestChunk()
        {
            Vector3 nextSpawnPosition = _lastChunk.EndPoint.position;
            Quaternion nextSpawnRotation = _lastChunk.EndPoint.rotation;
            
            Chunk.Chunk oldestChunk = _activeChunks.Dequeue();

            if (_owners.TryGetValue(oldestChunk, out ObjectPool<Chunk.Chunk> owingPool))
            {
                owingPool.Release(oldestChunk);
            }
            else
            {
                Debug.LogError($"No owning pool found for {oldestChunk.name}.", oldestChunk);
                
                enabled = false;
                return;
            }
            
            SpawnChunk(nextSpawnPosition, nextSpawnRotation);
        }

        private bool ValidateSetup()
        {
            if (chunkPrefabs == null || chunkPrefabs.Length == 0)
            {
                Debug.LogError("LevelManager requires at least one Chunk prefab.", this);
                
                return false;
            }

            for (int i = 0; i < chunkPrefabs.Length; i++)
            {
                Chunk.Chunk prefab = chunkPrefabs[i];

                if (prefab == null)
                {
                    Debug.LogError($"Chunk prefab at index {i} is missing", this);
                    
                    return false;
                }

                if (!prefab.IsConfigured)
                {
                    Debug.LogError($"Chunk prefab '{prefab.name}' requires a Start Point and End Point.", prefab);
                    
                    return false;
                }

                if (!prefab.ExtendsForward)
                {
                    Debug.LogError($"Chunk prefab '{prefab.name}' doesn't extends forward. " +
                                   $"Its End Point must be position ahead of its Star Point. " +
                                   $"Calculated forward length: {prefab.ForwardLength}", prefab);
                    
                    return false;
                }
            }
            
            return true;
        }
    }
}
