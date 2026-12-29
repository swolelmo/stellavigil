using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class Chunk : MonoBehaviour
{
    private static Materials MaterialLoader = new Materials();
    public const int ChunkSize = 8;
    private BlockType[,,] blocks = new BlockType[ChunkSize, ChunkSize, ChunkSize];

    public void InitFromHeightMap(int[,] heightMap)
    {
        for (int x = 0; x < ChunkSize; x++)
        {
            for (int z = 0; z < ChunkSize; z++)
            {
                for (int y = 0; y <= heightMap[x,z]; y++) {
                    if (y > 0) {
                        this.blocks[x, y, z] = BlockType.Grass;
                    } else {
                        this.blocks[x, y, z] = BlockType.Stone;
                    }
                }
            }
        }

        this.GenerateMesh();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<MeshFilter>().mesh = ChunkMesher.BuildMesh(this.blocks);
        GetComponent<MeshRenderer>().material = MaterialLoader.GetMaterial("Atlas");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void GenerateMesh()
    {
        var mesh = ChunkMesher.BuildMesh(this.blocks);
        GetComponent<MeshFilter>().sharedMesh = mesh;
        GetComponent<MeshCollider>().sharedMesh = mesh;
    }
}
