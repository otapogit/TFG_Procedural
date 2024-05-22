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
}
