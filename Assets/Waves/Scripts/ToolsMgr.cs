using UnityEngine;

public class ToolsMgr : MonoBehaviour
{
    public GlobalsMgr g;
    Mesh mesh;

    void Start()
    {
        mesh = new Mesh();
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.material.mainTextureScale = new Vector2(g.gridSize, g.gridSize);
    }

    public void ProcessWaves()
    {
        g.gridPoints = new Vector3[g.gridSize, g.gridSize];
        for(int i = 0; i < g.gridSize; i++)
        {
            for(int j = 0; j < g.gridSize; j++)
            {
                GameObject grid = g.grid[i, j];
                float forceTotal = 0;
                for(int s = 0; s < g.numSources; s++)
                {
                    SourceMgr source = g.sources[s];                    
                    float dx = grid.transform.position.x - source.transform.position.x;
                    float dz = grid.transform.position.z - source.transform.position.z;
                    float dist = Vector2.Distance(new Vector2(0, 0), new Vector2(dx, dz));
                    float loss = dist * g.lossPerUnit;
                    float force = source.force - loss;
                    if (force < 0) force = 0;
                    forceTotal += force;    
                }
                Vector3 pos = grid.transform.position;
                pos.y = forceTotal;
                grid.transform.position = pos;   
                g.gridPoints[i, j] = pos;
            }
        }
        g.toolsMgr.GenerateMeshFromGrid(g.gridPoints);
    }

    public Mesh GenerateMeshFromGrid(Vector3[,] grid)
    {
        int width = grid.GetLength(0);
        int height = grid.GetLength(1);

        // 1. Flatten vertices and generate UVs
        Vector3[] vertices = new Vector3[width * height];
        Vector2[] uvs = new Vector2[width * height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int index = y * width + x;
                vertices[index] = grid[x, y];
                uvs[index] = new Vector2((float)x / (width - 1), (float)y / (height - 1));
            }
        }

        // 2. Build triangles (2 triangles = 6 indices per grid quad)
        int[] triangles = new int[(width - 1) * (height - 1) * 6];
        int triIndex = 0;

        for (int y = 0; y < height - 1; y++)
        {
            for (int x = 0; x < width - 1; x++)
            {
                int bottomLeft = y * width + x;
                int bottomRight = bottomLeft + 1;
                int topLeft = (y + 1) * width + x;
                int topRight = topLeft + 1;

                // First triangle (clockwise winding)
                triangles[triIndex++] = bottomLeft;
                triangles[triIndex++] = topLeft;
                triangles[triIndex++] = topRight;

                // Second triangle (clockwise winding)
                triangles[triIndex++] = bottomLeft;
                triangles[triIndex++] = topRight;
                triangles[triIndex++] = bottomRight;
            }
        }

        // 3. Assemble and return the Mesh
        mesh.Clear();
        
        // Use 32-bit index format if the grid has more than 65,535 vertices
        if (vertices.Length > 65535)
        {
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        }

        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;
        return mesh;
    }

   void OnDestroy()
    {
        // Clean up the mesh from memory when the object is destroyed
        if (mesh != null)
        {
            Destroy(mesh);
        }
    }
}
