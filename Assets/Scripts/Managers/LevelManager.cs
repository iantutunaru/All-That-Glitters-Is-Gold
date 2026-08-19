using System.Collections.Generic;
using Pickup;
using UnityEngine;
using UnityEngine.Pool;

namespace Managers
{
    public class LevelManager : MonoBehaviour
    {
        [Header("Chunk Setup")] 
        [SerializeField] private Chunk.Chunk startingChunk;
        [SerializeField] private Chunk.Chunk[] chunkPrefabs;

        [Min(1)] 
        [SerializeField] private int activeChunkCount = 5;
        
        [Tooltip("Optional parent for spawned chunks.")]
        [SerializeField] private Transform chunkParent;

        [Header("Movement")] 
        [SerializeField] private RunSpeedController runSpeed;

        [Tooltip("A chunk is removed once its End Point passes this Z position")]
        [SerializeField] private float despawnZ = -10f;
        
        [Header("References")]
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private AudioManager audioManager;
        
        private readonly Queue<Chunk.Chunk> _activeChunks = new Queue<Chunk.Chunk>();
        private readonly Dictionary<Chunk.Chunk, ObjectPool<Chunk.Chunk>> _pools = new();
        private readonly Dictionary<Chunk.Chunk, ObjectPool<Chunk.Chunk>> _owners = new();
        private readonly List<Chunk.Chunk> _validPrefabs = new();

        private Chunk.Chunk _lastSelectedPrefab;
        private Chunk.Chunk.LaneMask _reachableLanes = Chunk.Chunk.LaneMask.All;
        
        private Chunk.Chunk _startingChunkInstance;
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
            _startingChunkInstance = Instantiate(startingChunk, chunkParent);
            
            _startingChunkInstance.PlaceStartAt(transform.position, transform.rotation);
            
            _startingChunkInstance.PrepareForUse(scoreManager, audioManager);
            _startingChunkInstance.gameObject.SetActive(true);
            
            _activeChunks.Enqueue(_startingChunkInstance);
            _lastChunk = _startingChunkInstance;

            _reachableLanes = startingChunk.FreeLanes;
            _lastSelectedPrefab = startingChunk;

            for (int i = 1; i < activeChunkCount; i++)
            {
                Chunk.Chunk newChunk = SpawnChunk(_lastChunk.EndPoint.position, _lastChunk.EndPoint.rotation);

                if (newChunk == null)
                {
                    return;
                }
            }
        }

        private Chunk.Chunk SpawnChunk(Vector3 spawnPosition, Quaternion spawnRotation)
        {
            Chunk.Chunk selectedPrefab = SelectNextPrefab();

            if (selectedPrefab == null)
            {
                enabled = false;
                return null;
            }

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
            
            newChunk.PrepareForUse(scoreManager, audioManager);
            newChunk.gameObject.SetActive(true);
            
            _activeChunks.Enqueue(newChunk);
            _lastChunk = newChunk;
            
            _lastSelectedPrefab = selectedPrefab;
            _reachableLanes = selectedPrefab.FreeLanes;
            
            return newChunk;
        }

        private Chunk.Chunk SelectNextPrefab()
        {
            _validPrefabs.Clear();

            foreach (Chunk.Chunk prefab in chunkPrefabs)
            {
                if (prefab == null || prefab == _lastSelectedPrefab)
                {
                    continue;
                }

                bool sharesSafeLane = (_reachableLanes & prefab.FreeLanes) != Chunk.Chunk.LaneMask.None;

                if (sharesSafeLane)
                {
                    _validPrefabs.Add(prefab);
                }
            }

            if (_validPrefabs.Count == 0)
            {
                Debug.LogError($"No valid chunk can follow `{_lastSelectedPrefab.name}`. " +
                $"Previous free lanes: {_reachableLanes}", this);
                
                return null;
            }
            
            int index = Random.Range(0, _validPrefabs.Count);
            return _validPrefabs[index];
        }

        private void MoveChunks()
        {
            float moveDistance = runSpeed.CurrentSpeed * Time.deltaTime;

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

            if (oldestChunk == _startingChunkInstance)
            {
                Destroy(oldestChunk.gameObject);
                _startingChunkInstance = null;
            } else if (_owners.TryGetValue(oldestChunk, out ObjectPool<Chunk.Chunk> owningPool))
            {
                owningPool.Release(oldestChunk);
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
            if (startingChunk == null || !startingChunk.IsConfigured || !startingChunk.ExtendsForward)
            {
                Debug.LogError($"LevelManager requires a valid starting chunk", this);
                return false;
            }
            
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
