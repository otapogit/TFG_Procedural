using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class WingStrategy : ScriptableObject {
    public abstract Wing GenerateWing(BuildingSettings settings, RectInt bounds, int numberLevels);
    public abstract Wing[] GenerateWings(BuildingSettings settings);
}
