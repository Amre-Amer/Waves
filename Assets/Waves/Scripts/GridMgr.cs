using UnityEngine;

public class GridMgr : MonoBehaviour
{
    public GlobalsMgr g;

    public void Init()
    {
        g.grid = new GameObject[g.gridSize, g.gridSize];        
        for(int i = 0; i < g.gridSize; i++)
        {
            for(int j = 0; j < g.gridSize; j++)
            {
                GameObject grid = Instantiate(g.prefabGrid, transform);
                Vector3 pos = new(i, 0, j);
                grid.transform.position = pos;   
                g.grid[i, j] = grid;             
            }
        }
    }
}
