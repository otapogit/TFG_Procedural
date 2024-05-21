using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingDemo : MonoBehaviour
{
    public BuildingSettings settings;
    // Start is called before the first frame update
    void Start()
    {
        Building s = BuildingGenerator.Generate(settings);
        GetComponent<BuildingRenderer>().Render(s);
        //Debug.Log(s);
    }

}
