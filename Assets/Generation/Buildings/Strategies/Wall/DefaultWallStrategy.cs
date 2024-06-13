using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "DefaultWallStrategy", menuName = "TFG_Procedural/Strategies/DefaultWallStrategy", order = 0)]
public class DefaultWallStrategy : WallStrategy
{
     public override Wall[] GenerateWalls(RectInt bounds, int level){
        Wall[] walls = new Wall[2*(bounds.size.x+bounds.size.y)];
            for(int i = 0; i < walls.Length; i++) {
                walls[i] = (Wall)0;
            }
        return walls;
     }
}
