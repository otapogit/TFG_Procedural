using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RandomRoofStrategy", menuName = "TFG_Procedural/Strategies/RandomRoofStrategy", order = 0)]

public class RandomRoofStrategy : RoofStrategy
{
    public override Roof GenerateRoof(BuildingSettings settings, RectInt bounds){
        return new Roof((RoofType)Random.Range(0,2));
    }
}
