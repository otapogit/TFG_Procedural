using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TerrainDemo : MonoBehaviour
{
    
    public TerrainGenerator.TerrainType SelectedOption;
    public TerrainSettings t_settings;
    [SerializeField] TMP_InputField inputSeed;
    // Start is called before the first frame update
    private void Awake() {
        GetComponent<TerrainGenerator>().SelectedOption = SelectedOption;
        GetComponent<TerrainGenerator>().t_settings = t_settings;
    }
    void Start()
    {
        if(inputSeed != null)
            inputSeed.onEndEdit.AddListener(InputListener);
        GetComponent<TerrainGenerator>().generateNew(t_settings,SelectedOption);  
    }


    void InputListener(string arg0){
        Debug.Log("Listened");
        GetComponent<TerrainGenerator>().setSeed(int.Parse(arg0));
        GetComponent<TerrainGenerator>().generateNew(t_settings,SelectedOption);  
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
