using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DefaultRoofStrategy", menuName = "TFG_Procedural/Strategies/RoofStrategy", order = 0)]
public class DefaultRoofStrategy : RoofStrategy
{
    public override Roof GenerateRoof(BuildingSettings settings, RectInt bounds){
        return new Roof((RoofType)Random.Range(0,2));
    }
}
