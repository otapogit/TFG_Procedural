using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class BuildingGenerator
{
    public static Building Generate(BuildingSettings settings){
        return new Building(settings.Size.x,settings.Size.y,GenerateWings(settings));
    }
    static Wing[] GenerateWings(BuildingSettings settings){
        return new Wing[]{GenerateWing(settings, new RectInt(0,0,settings.Size.x,settings.Size.y),1) };
    }
    static Wing GenerateWing(BuildingSettings settings, RectInt bounds, int numberLevels){
        return new Wing(
            bounds,
            GenerateLevels(settings, bounds, numberLevels),
            GenerateRoof(settings, bounds)
        );
    }
    static Wall[] GenerateWalls(BuildingSettings settings, RectInt bounds, int numberLevels){
        return new Wall[(bounds.size.x+bounds.size.y)*2];
    }
    static Roof GenerateRoof(BuildingSettings settings, RectInt bounds){
        return new Roof((RoofType) 1);
    }
    static Floor GenerateFloor(BuildingSettings settings, RectInt bounds, int numberLevels){
        return new Floor();
    }
    static Level[] GenerateLevels(BuildingSettings settings, RectInt bounds, int numberLevels){
        return new Level[]{GenerateLevel(settings, bounds, 1)};
    }
    static Level GenerateLevel(BuildingSettings settings, RectInt bounds, int Level){
        return new Level(0, GenerateWalls(settings, bounds, Level), GenerateFloor(settings, bounds, Level));
    }

}

