using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Roof
{
    RoofType type;

    public RoofType Type { get => type; }

    public Roof(RoofType typ){
        type = typ;
    }

    public override string ToString(){
        return "Roof: " + type.ToString();
    }
}
public enum RoofType{
    type1,
    type2
}
