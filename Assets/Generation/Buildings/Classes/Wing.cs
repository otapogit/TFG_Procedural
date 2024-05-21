using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wing
{
    RectInt bounds;
    Level[] levels;
    Roof roof;

    public RectInt Bounds { get => bounds; }
    public Level[] Levels { get => levels; }
    public Roof GetRoof { get => roof; }

    public Wing(RectInt bnds){
        bounds = bnds;
    }
    public Wing(RectInt bnds, Level[] levs, Roof rf){
        bounds = bnds;
        levels = levs;
        roof = rf;
    }

    public override string ToString(){
        string wing = "wing(" + bounds.ToString() + "):\n";
        foreach(Level l in levels){
            wing += "\t" + l.ToString() + "\n";
        }
        wing += "\t" + roof.ToString() + "\n";
        return wing;
    }
}
