using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public abstract class LevelStrategy : ScriptableObject {
    public abstract Level GenerateLevel(BuildingSettings settings, RectInt bounds, int Level);
}
