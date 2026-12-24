using UnityEngine;

public class TerrainGeneration : MonoBehaviour
{
    private const float F = 0.3660254038f;
    private static Materials MaterialLoader = new Materials();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var grass = MaterialLoader.GetMaterial("GrassBlock");

        var simplex = new SimplexNoise(Random.Range(0, 100));
        int size = 32;
        for (int i = 0; i < size; i++) {
            for (int j = 0; j < size; j++) {
                GameObject myCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                float noise = (float) simplex.EvaluateFbm((float)i / size, (float)j / size, 8, 2.0, 0.7);
                int y = Mathf.RoundToInt(noise * 10);
                myCube.transform.position = new Vector3(i, y, j);
                var renderer = myCube.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = grass;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
