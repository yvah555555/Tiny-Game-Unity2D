using System.Collections.Generic;
using UnityEngine;

public class InfiniteMapGenerator : MonoBehaviour
{
    [Header("Cấu hình Chunk")]
    public GameObject groundChunkPrefab;
    public float chunkSize = 20f;
    public int viewDistanceInChunks = 2;

    [Header("Cấu hình Vật cản ngẫu nhiên")]
    public GameObject[] obstaclePrefabs;
    public int minObstaclesPerChunk = 3;
    public int maxObstaclesPerChunk = 8;
    public float safeSpawnRadius = 4f;

    private Dictionary<Vector2Int, GameObject> spawnedChunks = new Dictionary<Vector2Int, GameObject>();

    private void Update()
    {
        if (PlayerController.Instance == null || groundChunkPrefab == null) return;

        Vector3 playerPos = PlayerController.Instance.transform.position;
        Vector2Int currentChunkCoord = new Vector2Int(
            Mathf.RoundToInt(playerPos.x / chunkSize),
            Mathf.RoundToInt(playerPos.y / chunkSize)
        );

        HashSet<Vector2Int> neededChunks = new HashSet<Vector2Int>();

        for (int x = -viewDistanceInChunks; x <= viewDistanceInChunks; x++)
        {
            for (int y = -viewDistanceInChunks; y <= viewDistanceInChunks; y++)
            {
                Vector2Int coord = new Vector2Int(currentChunkCoord.x + x, currentChunkCoord.y + y);
                neededChunks.Add(coord);

                if (!spawnedChunks.ContainsKey(coord))
                {
                    SpawnChunk(coord);
                }
            }
        }

        List<Vector2Int> chunksToRemove = new List<Vector2Int>();
        foreach (var kvp in spawnedChunks)
        {
            if (!neededChunks.Contains(kvp.Key))
            {
                Destroy(kvp.Value);
                chunksToRemove.Add(kvp.Key);
            }
        }

        foreach (Vector2Int coord in chunksToRemove)
        {
            spawnedChunks.Remove(coord);
        }
    }

    private void SpawnChunk(Vector2Int coord)
    {
        Vector3 chunkWorldPos = new Vector3(coord.x * chunkSize, coord.y * chunkSize, 0f);
        GameObject chunkObj = Instantiate(groundChunkPrefab, chunkWorldPos, Quaternion.identity, transform);
        spawnedChunks.Add(coord, chunkObj);

        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0) return;

        int seed = coord.x * 73856093 ^ coord.y * 19349663;
        System.Random prng = new System.Random(seed);

        int obstacleCount = prng.Next(minObstaclesPerChunk, maxObstaclesPerChunk + 1);
        float halfSize = chunkSize * 0.45f;

        for (int i = 0; i < obstacleCount; i++)
        {
            float offsetX = (float)(prng.NextDouble() * 2.0 - 1.0) * halfSize;
            float offsetY = (float)(prng.NextDouble() * 2.0 - 1.0) * halfSize;
            Vector3 obstaclePos = chunkWorldPos + new Vector3(offsetX, offsetY, 0f);

            if (Vector2.Distance(obstaclePos, Vector2.zero) < safeSpawnRadius) continue;

            int prefabIndex = prng.Next(0, obstaclePrefabs.Length);
            Instantiate(obstaclePrefabs[prefabIndex], obstaclePos, Quaternion.identity, chunkObj.transform);
        }
    }
}