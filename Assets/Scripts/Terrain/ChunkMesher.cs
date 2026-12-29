using System.Collections.Generic;
using UnityEngine;

public class ChunkMesher
{
    private const int AtlasGridSize = 5;
    private const float TileSize = 1f / AtlasGridSize;

    private static readonly Vector3Int[] FaceDirections = new Vector3Int[]
    {
        new Vector3Int( 0,  0,  1), // 0: Front (+Z)
        new Vector3Int( 1,  0,  0), // 1: Right (+X)
        new Vector3Int( 0,  0, -1), // 2: Back (-Z)
        new Vector3Int(-1,  0,  0), // 3: Left (-X)
        new Vector3Int( 0,  1,  0), // 4: Top (+Y)
        new Vector3Int( 0, -1,  0)  // 5: Bottom (-Y)
    };

    private static readonly Vector3[,] FaceVertices = new Vector3[6, 4]
    {
        { new Vector3(1, 0, 1), new Vector3(1, 1, 1), new Vector3(0, 1, 1), new Vector3(0, 0, 1) }, // Front
        { new Vector3(1, 0, 0), new Vector3(1, 1, 0), new Vector3(1, 1, 1), new Vector3(1, 0, 1) }, // Right
        { new Vector3(0, 0, 0), new Vector3(0, 1, 0), new Vector3(1, 1, 0), new Vector3(1, 0, 0) }, // Back
        { new Vector3(0, 0, 1), new Vector3(0, 1, 1), new Vector3(0, 1, 0), new Vector3(0, 0, 0) }, // Left
        { new Vector3(0, 1, 1), new Vector3(1, 1, 1), new Vector3(1, 1, 0), new Vector3(0, 1, 0) }, // Top
        { new Vector3(0, 0, 0), new Vector3(1, 0, 0), new Vector3(1, 0, 1), new Vector3(0, 0, 1) }  // Bottom
    };

    public static Mesh BuildMesh(BlockType[,,] blocks)
    {   
        List<Vector3> vertices = new();
        List<int> triangles = new();
        List<Vector2> uvs = new();

        for (int x = 0; x < Chunk.ChunkSize; x++)
        {
            for (int y = 0; y < Chunk.ChunkSize; y++)
            {
                for (int z = 0; z < Chunk.ChunkSize; z++)
                {
                    BlockType block = blocks[x, y, z];
                    if (block == BlockType.Air) continue;

                    Vector3Int pos = new Vector3Int(x, y, z);

                    for (int face = 0; face < 6; face++)
                    {
                        if (IsVoxelAir(blocks, pos + FaceDirections[face]))
                        {
                            AddFace(pos, face, block, vertices, triangles, uvs);
                        }
                    }
                }
            }
        }

        Mesh mesh = new Mesh();
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.SetUVs(0, uvs);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }

    private static void AddFace(
            Vector3 blockPos,
            int faceIndex,
            BlockType block,
            List<Vector3> vertices,
            List<int> triangles,
            List<Vector2> uvs)
    {
        int vertexStartIndex = vertices.Count;

        for (int i = 0; i < 4; i++)
        {
            vertices.Add(blockPos + FaceVertices[faceIndex, i]);
        }

        triangles.Add(vertexStartIndex + 0);
        triangles.Add(vertexStartIndex + 1);
        triangles.Add(vertexStartIndex + 2);
        triangles.Add(vertexStartIndex + 0);
        triangles.Add(vertexStartIndex + 2);
        triangles.Add(vertexStartIndex + 3);

        // Look up tile coordinates (col, row) for this block and face
        Vector2Int tileCoord = GetTileCoordinate(block, faceIndex);

        float uMin = tileCoord.x * TileSize;
        float uMax = (tileCoord.x + 1) * TileSize;
        float vMin = tileCoord.y * TileSize;
        float vMax = (tileCoord.y + 1) * TileSize;

        // Match vertex winding order: Bottom-Left, Top-Left, Top-Right, Bottom-Right
        uvs.Add(new Vector2(uMin, vMin));
        uvs.Add(new Vector2(uMin, vMax));
        uvs.Add(new Vector2(uMax, vMax));
        uvs.Add(new Vector2(uMax, vMin));
    }

    private static bool IsVoxelAir(BlockType[,,] blocks, Vector3Int pos)
    {
        if (pos.x < 0 || pos.x >= Chunk.ChunkSize ||
            pos.y < 0 || pos.y >= Chunk.ChunkSize ||
            pos.z < 0 || pos.z >= Chunk.ChunkSize)
        {
            return true;
        }

        return blocks[pos.x, pos.y, pos.z] == BlockType.Air;
    }

    private static Vector2Int GetTileCoordinate(BlockType block, int faceIndex)
    {
        switch (block)
        {
            case BlockType.Grass:
                if (faceIndex == 4) return new Vector2Int(0, 4); // Top (+Y)
                if (faceIndex == 5) return new Vector2Int(2, 4); // Bottom (-Y uses Dirt)
                return new Vector2Int(1, 4);                     // Sides

            case BlockType.Dirt:
                return new Vector2Int(2, 4);

            case BlockType.Stone:
            default:
                return new Vector2Int(2, 4);
        }
    }
}
