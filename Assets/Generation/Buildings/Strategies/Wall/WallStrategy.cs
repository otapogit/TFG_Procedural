using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public abstract class WallStrategy : ScriptableObject {
    public abstract Wall[] GenerateWalls(RectInt bounds, int level);
}
