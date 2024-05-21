using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class BuildingGenerator
{
    public static Building Generate(){
        return new Building(1,1,
            new Wing[] {
                new Wing(
                    new RectInt(0,0,1,1),
                    new Level[]{
                        new Level(0, new Wall[(1+1)*2], (Floor) 1)
                    },
                    new  Roof((RoofType) 1) 
                )

            }
        );
    }
}

