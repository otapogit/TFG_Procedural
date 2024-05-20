using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TerrainSettings", menuName = "TFG_Procedural/TerrainSettings", order = 0)]
public class TerrainSettings : ScriptableObject {

    public int xlength;
    public int ylength;
    public int seed;
    public Material sourceMaterial;

}
