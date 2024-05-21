using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Building s = BuildingGenerator.Generate();
        GetComponent<BuildingRenderer>().Render(s);
        //Debug.Log(s);
    }

}
