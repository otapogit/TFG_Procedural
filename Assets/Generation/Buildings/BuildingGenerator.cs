using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class BuildingGenerator
{
    public static Building Generate(BuildingSettings settings){
        return new Building(settings.Size.x,settings.Size.y,
        settings.wingStrategy != null ? 
                settings.wingStrategy.GenerateWings(settings):
                ((WingStrategy)ScriptableObject.CreateInstance<DefaultWingStrategy>()).GenerateWings(settings));
    }


    static Wing[] GenerateWings(BuildingSettings settings){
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
            if(settings.wingStrategy != null){
            wongs[i] = settings.wingStrategy.GenerateWing(settings, 
                    new RectInt((int)((float)i/(float)wingNum*(float)sizeX),0,
                        sizeX/wingNum,sizeY),
                    settings.NumberofLevels);
            }else{
                //XDXDXD
                ((WingStrategy)ScriptableObject.CreateInstance<DefaultWingStrategy>()).GenerateWing(settings, 
                    new RectInt((int)((float)i/(float)wingNum*(float)sizeX),0,
                        sizeX/wingNum,sizeY),
                    settings.NumberofLevels);
            }
        }
        return wongs;
    }



    public static Floor GenerateFloor(){
        return new Floor();
    }

    public static Level[] GenerateLevels(BuildingSettings settings, RectInt bounds, int numberLevels){
        Level[] levs = new Level[numberLevels];
        for(int i = 1; i <= numberLevels; i++) {
            if(settings.levelStrategy != null) 
                levs[i-1] = settings.levelStrategy.GenerateLevel(settings,bounds, i);
            else
                levs[i-1] = ((LevelStrategy)ScriptableObject.CreateInstance<DefaultLevelStrategy>()).GenerateLevel(settings,bounds, i);
        }
        return levs;
    }

    #region OLD

    /*static Wing GenerateWing(BuildingSettings settings, RectInt bounds, int numberLevels){
        return new Wing(
            bounds,
            GenerateLevels(settings, bounds, numberLevels),
            settings.roofStrategy != null ? 
                settings.roofStrategy.GenerateRoof(settings,bounds):
                ((RoofStrategy)ScriptableObject.CreateInstance<DefaultRoofStrategy>()).GenerateRoof(settings,bounds)
        );
    }*/
    /*
    static Level GenerateLevel(BuildingSettings settings, RectInt bounds, int Level){
        return new Level(0, 
                settings.wStrategy != null ? 
                settings.wStrategy.GenerateWalls(bounds, Level):
                ((WallStrategy)ScriptableObject.CreateInstance<DefaultWallStrategy>()).GenerateWalls(bounds,Level), 
                GenerateFloor());
    }
    */
        //static Wall[] GenerateWalls(BuildingSettings settings, RectInt bounds, int numberLevels){
    //    return new Wall[(bounds.size.x+bounds.size.y)*2];
    //}
    //static Roof GenerateRoof(BuildingSettings settings, RectInt bounds){
    //    return new Roof((RoofType) 1);
    //}
    #endregion
}

