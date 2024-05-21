using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level
{
    int height;
    Wall[] walls;
    Floor floor;

    public int Height { get => height;}
    public Wall[] Walls { get => walls;}
    public Floor GetFloor { get => floor;}

    public Level(int Heig, Wall[] wal, Floor flr){
        height = Heig;
        walls = wal;
        floor = flr;
    }

    public override string ToString(){
        string level = "Level " + height + "\n";
        level += "\t\tWalls: ";
        foreach(Wall w in walls){
            level += w.ToString() + ", ";
        }
        level += "\n\t\tFloor: " + floor.ToString(); 
        return level;
    }

}
