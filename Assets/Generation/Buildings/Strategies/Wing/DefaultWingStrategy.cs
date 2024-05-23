using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DefaultWingStrategy", menuName = "TFG_Procedural/Strategies/DefaultWingStrategy", order = 0)]
public class DefaultWingStrategy : WingStrategy
{
    public override Wing GenerateWing(BuildingSettings settings, RectInt bounds, int numberLevels){
        return new Wing(
            bounds,
            BuildingGenerator.GenerateLevels(settings, bounds, numberLevels),
            settings.roofStrategy != null ? 
                settings.roofStrategy.GenerateRoof(settings,bounds):
                ((RoofStrategy)ScriptableObject.CreateInstance<DefaultRoofStrategy>()).GenerateRoof(settings,bounds)
        );
    }
    public override Wing[] GenerateWings(BuildingSettings settings){
        int wingNum = settings.NumberofWings;
        Wing[] wongs = new Wing[wingNum];
        int sizeX = settings.Size.x;
        int sizeY = settings.Size.y;
        //RectInt works as rectInt(xMin,yMin,Width,Height)
        //ALL of this for dividing building in wings of EQUAL size
        for(int i = 0; i < wingNum; i++) {
            //Different lengths of wings because i can
            //Equally asigning wing space
            wongs[i] = GenerateWing(settings, 
                    new RectInt((int)((float)i/(float)wingNum*(float)sizeX),0,
                        sizeX/wingNum,sizeY),
                    settings.NumberofLevels);

        }
        return wongs;
    }
}
