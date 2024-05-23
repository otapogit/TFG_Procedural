using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DifHeightWingStrategy", menuName = "TFG_Procedural/Strategies/DifHeightWingStrategy", order = 0)]
public class DifHeightWingStrategy : WingStrategy
{
    public override Wing GenerateWing(BuildingSettings settings, RectInt bounds, int numberLevels){
        return new Wing(
            bounds,
            GenerateLevels(settings, bounds, numberLevels),
            settings.roofStrategy != null ? 
                settings.roofStrategy.GenerateRoof(settings,bounds):
                ((RoofStrategy)ScriptableObject.CreateInstance<DefaultRoofStrategy>()).GenerateRoof(settings,bounds)
        );
    }

    Level[] GenerateLevels(BuildingSettings settings, RectInt bounds, int numberLevels){
        int actNum = Random.Range(1,numberLevels+1); //Int random.Range is exclusive on 2nd parameter
        Level[] levs = new Level[actNum];
        for(int i = 1; i <= actNum; i++) {
            if(settings.levelStrategy != null) 
                levs[i-1] = settings.levelStrategy.GenerateLevel(settings,bounds, i);
            else
                levs[i-1] = ((LevelStrategy)ScriptableObject.CreateInstance<DefaultLevelStrategy>()).GenerateLevel(settings,bounds, i);
        }
        return levs;
    }
    public override Wing[] GenerateWings(BuildingSettings settings){
        int wingNum = settings.NumberofWings;
        Wing[] wongs = new Wing[wingNum];
        int sizeX = settings.Size.x;
        int sizeY ;
        //RectInt works as rectInt(xMin,yMin,Width,Height)
        //ALL of this for dividing building in wings of EQUAL size
        for(int i = 0; i < wingNum; i++) {
            //Different lengths of wings because i can
            sizeY = Random.Range(1,settings.Size.y+1);
            //Equally asigning wing space
            wongs[i] = GenerateWing(settings, 
                    new RectInt((int)((float)i/(float)wingNum*(float)sizeX),0,
                        sizeX/wingNum,sizeY),
                    settings.NumberofLevels);
        }
        return wongs;
    }
}
