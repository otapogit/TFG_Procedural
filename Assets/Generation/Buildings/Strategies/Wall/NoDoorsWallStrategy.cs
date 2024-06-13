using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "NoDoorsWallStrategy", menuName = "TFG_Procedural/Strategies/NoDoorsWallStrategy", order = 0)]

public class NoDoorsWallStrategy : WallStrategy
{
    public override Wall[] GenerateWalls(RectInt bounds, int level){
        Wall[] walls = new Wall[2*(bounds.size.x+bounds.size.y)];
        if(level!= 1){
            for(int i = 0; i < walls.Length; i++) {
                walls[i] = (Wall)Random.Range(0,4);
            }
        }else{
            for(int i = 0; i < walls.Length; i++) {
                //Up to six includes doors
                walls[i] = (Wall)Random.Range(0,6);
            }
        }
        return walls;
    }
}
