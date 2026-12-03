using UnityEngine;

public class SourcesMgr : MonoBehaviour
{
    public GlobalsMgr g;
    float ang;
    float angDelta;

    void Awake()
    {
        angDelta = 2;    
    }

    public void Init()
    {
        g.sources = new SourceMgr[g.numSources];
        for(int s = 0; s < g.numSources; s++)
        {
            SourceMgr source = Instantiate(g.prefabSource, transform);
            source.g = g;
            source.phase = Random.Range(0, 360f);
            source.i = Random.Range(0, g.gridSize);
            source.j = Random.Range(0, g.gridSize);
            source.transform.position = new(source.i, 0, source.j);
            g.sources[s] = source;
        }        
    }

    void Update()
    {
        for(int s = 0; s < g.numSources; s++)
        {
            SourceMgr source = g.sources[s];
            float force = Mathf.Cos((ang + source.phase) * Mathf.Deg2Rad);
            source.force = force;
            Vector3 pos = source.transform.position;
            pos.y = force;
            source.transform.position = pos;
        }
        ang += angDelta;
    }
}
