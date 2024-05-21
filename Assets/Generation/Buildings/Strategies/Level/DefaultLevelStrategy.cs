using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DefaultLevelStrategy", menuName = "TFG_Procedural/Strategies/DefaultLevelStrategy", order = 0)]
public class DefaultLevelStrategy : LevelStrategy
{
   public override Level GenerateLevel(BuildingSettings settings, RectInt bounds, int Level){
   
      Wall[] walls;
      if(settings.wStrategy != null)
         walls = settings.wStrategy.GenerateWalls(bounds, Level);
      else
         walls = ((WallStrategy)ScriptableObject.CreateInstance<DefaultWallStrategy>()).GenerateWalls(bounds,Level);
      return new Level(Level, walls, new Floor());
   }
}
