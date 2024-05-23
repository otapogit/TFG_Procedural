using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

[RequireComponent(typeof(BuildingTerrainGenerator))]
public class CompleteDemo : MonoBehaviour
{
    public BuildingSettings bldSettings;
    public TerrainSettings t_settings;
    [SerializeField] TMP_InputField inputSeed;
    [SerializeField] TMP_Dropdown dropDown;
    // Start is called before the first frame update
    private void Awake() {
        GetComponent<BuildingTerrainGenerator>().SelectedOption = (TerrainGenerator.TerrainType) 4;
        GetComponent<BuildingTerrainGenerator>().t_settings = t_settings;
        if(inputSeed != null)
            inputSeed.onEndEdit.AddListener(InputListener);
        if(dropDown != null)
            dropDown.onValueChanged.AddListener(ChangedOption);
    }


    void generateNew(){
        GetComponent<BuildingTerrainGenerator>().generateNew(t_settings);
        //GetComponent<BuildingTerrainGenerator>().generateNew(t_settings,bldSettings); 
    }

    void ChangedOption(int val){
        GetComponent<BuildingTerrainGenerator>().SelectedOption = (TerrainGenerator.TerrainType) val;
    }

    void InputListener(string arg0){
        Debug.Log("Listened");
        try{
        GetComponent<BuildingTerrainGenerator>().setSeed(int.Parse(arg0));
        Random.InitState(int.Parse(arg0));
        generateNew();
        }catch{
        }  
    }
}
