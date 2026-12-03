using UnityEngine;

public class GlobalsMgr : MonoBehaviour
{
    
    public ToolsMgr toolsMgr;
    public GridMgr gridMgr;
    public SourcesMgr sourcesMgr;
    public int gridSize;
    public int numSources;
    public float lossPerUnit;
    public GameObject[,] grid;
    public Vector3[,] gridPoints;
    public SourceMgr[] sources;
    public GameObject prefabGrid;
    public SourceMgr prefabSource;

    void Awake()
    {
        gridSize = 30;    
        numSources = 15; 
        lossPerUnit = .125f;
    }
}
