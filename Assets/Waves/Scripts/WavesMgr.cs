using UnityEngine;

public class WavesMgr : MonoBehaviour
{
    public GlobalsMgr g;

    void Start()
    {
        g.gridMgr.Init();
        g.sourcesMgr.Init();
    }

    void Update()
    {
        g.toolsMgr.ProcessWaves();
    }
}
