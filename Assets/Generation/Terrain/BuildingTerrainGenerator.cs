using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LibNoise.Generator;


[RequireComponent(typeof(MeshFilter),typeof(MeshRenderer),typeof(BuildingRenderer))]
public class BuildingTerrainGenerator : TerrainGenerator
{

    public BuildingSettings b_settings;
    public float cutoffBuilding;
    private Perlin buildingp;
    private List<Transform> bList;
    private Dictionary<int,List<int>> occupiedPos;

    void Awake(){
        bList = new List<Transform>();
    }

    void initNoises(){
        base.initNoises();
        initBuildingPerlin();
    }

    void initBuildingPerlin(){
        buildingp = new Perlin();
        buildingp.Frequency = .045f;
        buildingp.Lacunarity = 2;
        buildingp.OctaveCount = 3;
        buildingp.Persistence = .3f;
        buildingp.Seed = this.seed;
    }

    float GetNoiseValue(int option, int x, int y){
        if(option!= 4){
            return base.GetNoiseValue(option,x,y);
        }else{
            return (float)buildingp.GetValue(x,0,y);
        }
    }

    public void generateNew(TerrainSettings sett){
        getSettings(sett);
        initVariables();
        initNoises();
        GenerateTerrain((int)SelectedOption);
    }

    public void generateNew(TerrainSettings sett, BuildingSettings settings){
                
        getSettings(sett);
        initVariables();
        initNoises();
        GenerateTerrainBuildings(settings);

    }

    void destroyBuildings(){
        foreach(Transform build in bList){
            Destroy(build.gameObject);
        }
        bList = new List<Transform>();
        occupiedPos = new Dictionary<int,List<int>>();
        for(int i = 0; i < xlength; i++) {
            occupiedPos.Add(i,new List<int>());
        }
    }

    protected void GenerateTerrain(int option){
        destroyBuildings();
        _mesh.Clear();
        for(int i = 0; i < xlength; i++){
            for(int j = 0; j<ylength; j++){
                float ycoord = GetNoiseValue(option,i,j);
                float height = Map(0,mapMax,-1,1,ycoord);
                vertices[xlength*i+j] = new Vector3(i,height,j);
                uvs[xlength*i+j] = new Vector2(i / (float)xlength, j / (float)ylength);
                colors[xlength*i+j] = Color32.Lerp(Color.black, Color.green, ycoord);
            }
        }
        completeMesh();
    }


#region buildings
    void GenerateTerrainBuildings(BuildingSettings settings){
        _mesh.Clear();
        destroyBuildings();

        Building b; 
        Transform t;
        List<int> tempList;
        for(int i = 0; i < xlength; i++){
            for(int j = 0; j<ylength; j++){
                float ycoord = GetNoiseValue(0,i,j);
                float height = Map(0,mapMax,-1,1,ycoord);
                vertices[xlength*i+j] = new Vector3(i,height,j);
                uvs[xlength*i+j] = new Vector2(i / (float)xlength, j / (float)ylength);
                colors[xlength*i+j] = Color32.Lerp(Color.black, Color.green, ycoord);

                float build = GetNoiseValue(4,i,j);
                occupiedPos.TryGetValue(i,out tempList);

                if(build > cutoffBuilding && !tempList.Contains(j) && !(height > mapMax/1.75f) && height > 8.25f){
                    b = BuildingGenerator.Generate(settings);
                    t = GetComponent<BuildingRenderer>().Render(b);
                    // 0,84/1 = 1/x -> x = 1,19
                    t.localScale = new Vector3(1f,1.19f,1f);
                    
                    //For deleting
                    bList.Add(t);

                    /*
                    float cumm = 0;
                    float many = 0;
                    //getting median height
                    for(int bsizeX = 0; bsizeX < settings.Size.x; bsizeX++) {
                        for(int bsizeY = 0; bsizeY < settings.Size.y; bsizeY++){
                            float ycoord2 = GetNoiseValue(0,i+ bsizeX,j + bsizeY);
                            float height2 = Map(0,mapMax,-1,1,ycoord2);
                            cumm += height2;
                            many++;
                        }
                    }
                    t.position = new Vector3(i,cumm/many - .05f,j);
                    */
                    float min = float.MaxValue;
                    for(int bsizeX = 0; bsizeX < settings.Size.x; bsizeX++) {
                        for(int bsizeY = 0; bsizeY < settings.Size.y; bsizeY++){
                            float ycoord2 = GetNoiseValue(0,i+ bsizeX,j + bsizeY);
                            float height2 = Map(0,mapMax,-1,1,ycoord2);
                            min = Mathf.Min(height2,min);
                        }
                    }
                    t.position = new Vector3(i,min - .3f,j);

                    for(int bsizeX = 0; bsizeX < settings.Size.x; bsizeX++) {
                        if(i + bsizeX >= xlength) break;
                        occupiedPos.TryGetValue(i+ bsizeX,out tempList);
                        for(int bsizeY = 0; bsizeY < settings.Size.y; bsizeY++){
                            tempList.Add(j + bsizeY);
                        }
                    }

                }

            }
        }
        completeMesh();
    }
#endregion
}
