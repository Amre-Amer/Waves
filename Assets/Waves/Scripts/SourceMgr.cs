using System.Collections.Generic;
using UnityEngine;

public class SourceMgr : MonoBehaviour
{
    public GlobalsMgr g;
    public int i;
    public int j;
    public float force;
    public float phase;
    public List<float> history = new();
}
