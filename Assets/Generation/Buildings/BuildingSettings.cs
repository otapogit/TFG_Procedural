using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "BuildingSettings", menuName = "TFG_Procedural/BuildingSettings", order = 0)]
public class BuildingSettings : ScriptableObject {
    public Vector2Int buildingSize;
    public Vector2Int Size { get { return buildingSize; } }
    public int NumberofLevels;
    public int NumberofWings;
    public WallStrategy wStrategy;
    public RoofStrategy roofStrategy;
    public LevelStrategy levelStrategy;
    public WingStrategy wingStrategy;

}

