using UnityEngine;
using Unity.Scripting.LifecycleManagement;

[NoAutoStaticsCleanup]
public class TerrainGeneration : MonoBehaviour
{
    private static Materials MaterialLoader = new Materials();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var simplex = new SimplexNoise(1);
        int[,] heightMap = new int[Chunk.ChunkSize, Chunk.ChunkSize];
        for (int x = 0; x < Chunk.ChunkSize; x++) {
            for (int z = 0; z < Chunk.ChunkSize; z++) {
                float noise = (float) simplex.EvaluateFbm((float)x / Chunk.ChunkSize, (float)z / Chunk.ChunkSize, 8, 2.0, 0.7);
                int y = Mathf.RoundToInt((noise + 1) * 4);
                heightMap[x,z] = y;
            }
        }

        var chunkObj = new GameObject("Chunk");
        var chunk = chunkObj.AddComponent<Chunk>();
        chunk.InitFromHeightMap(heightMap);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
