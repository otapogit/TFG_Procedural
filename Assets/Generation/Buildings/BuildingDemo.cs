using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BuildingRenderer))]
public class BuildingDemo : MonoBehaviour
{
    public BuildingSettings settings;
    // Start is called before the first frame update
    void Start()
    {
        Building s = BuildingGenerator.Generate(settings);
        Transform t = GetComponent<BuildingRenderer>().Render(s);
        //t.position =  new Vector3(10,10,10);
        //Debug.Log(s);
    }

}
