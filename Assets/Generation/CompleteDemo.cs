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
    [SerializeField] Toggle bldToggle;
    [SerializeField] Button generateButton;
    [SerializeField] Slider alphaSlider;
    [SerializeField] Slider cutoffSlider;
    [SerializeField] TMP_Text alphaNum;
    [SerializeField] TMP_Text cutoffNum;

    private int seed;


    // Start is called before the first frame update
    private void Awake() {
        GetComponent<BuildingTerrainGenerator>().SelectedOption = (TerrainGenerator.TerrainType) 0;
        GetComponent<BuildingTerrainGenerator>().t_settings = t_settings;
        if(inputSeed != null)
            inputSeed.onEndEdit.AddListener(InputListener);
        if(dropDown != null)
            dropDown.onValueChanged.AddListener(ChangedOption);
        if(generateButton != null)
            generateButton.onClick.AddListener(generateNew);
    }

    void Update()
    {
        GetComponent<BuildingTerrainGenerator>().cutoffBuilding = ((int)(cutoffSlider.value*100f)/100f);
        GetComponent<BuildingTerrainGenerator>().opAlpha = ((int)(alphaSlider.value*100f)/100f);
        alphaNum.text = ((int)(alphaSlider.value*100f)/100f).ToString();
        cutoffNum.text = ((int)(cutoffSlider.value*100f)/100f).ToString();
    }

    void generateNew(){
        //GetComponent<BuildingTerrainGenerator>().generateNew(t_settings,bldSettings); 
        Random.InitState(seed);
        try{
            if(bldToggle.isOn && GetComponent<BuildingTerrainGenerator>().SelectedOption == (TerrainGenerator.TerrainType) 0){
                GetComponent<BuildingTerrainGenerator>().generateNew(t_settings,bldSettings); 
            }
            else
                GetComponent<BuildingTerrainGenerator>().generateNew(t_settings);

        }catch{
           GetComponent<BuildingTerrainGenerator>().generateNew(t_settings); 
        }
    }

    void ChangedOption(int val){
        GetComponent<BuildingTerrainGenerator>().SelectedOption = (TerrainGenerator.TerrainType) val;
    }

    void InputListener(string arg0){
        try{
            seed = int.Parse(arg0);
            GetComponent<BuildingTerrainGenerator>().setSeed(int.Parse(arg0));
            Random.InitState(int.Parse(arg0));
        }catch{
        }  
    }
}
