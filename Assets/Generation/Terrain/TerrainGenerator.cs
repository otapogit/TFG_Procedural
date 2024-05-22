using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LibNoise.Generator;
using TMPro;
using UnityEngine.UI;

public class TerrainGenerator : MonoBehaviour
{

    public enum TerrainType{
        Combined,
        Noise1,
        Noise2,
        Noise3,
        BuildingNoise
    }


    
    public TerrainType SelectedOption;
    public TerrainSettings t_settings;
    public bool Generate;
    public float mapMax;
    public float opAlpha;

    private Material source;
    private int xlength,ylength;
    protected int seed;
    private float max;
    private Perlin p1,p2,p3,buildingp;
    private Mesh _mesh;
    private Vector3[] vertices;
    private Color32[] colors;
    private Vector2[] uvs;
    private int[] triangles;
    private Texture2D uTexture;

    // Start is called before the first frame update
    void Start()
    {
        seed = t_settings.seed;
        if(Generate)
            generateNew(t_settings,SelectedOption);

    }

    public void generateNew(TerrainSettings sett, TerrainType SelectedOpt){
        
        getSettings(sett);

        initVariables();
        initNoises();

        GenerateTerrain((int)SelectedOpt);

    }


    void getSettings(TerrainSettings settings){
        xlength = settings.xlength;
        ylength = settings.ylength;
        source = settings.sourceMaterial;
    }

    void initNoises(){
        initPerlin1();
        initPerlin2();
        initPerlin3();
        initBuildingPerlin();
    }

    void initVariables(){
        _mesh = new Mesh{
            name = "Generated Mesh"
        };
        vertices = new Vector3[xlength*ylength];
        uvs = new Vector2[xlength*ylength];
        triangles = new int[(xlength-1)*(ylength-1)*6];
        colors = new Color32[xlength*ylength];

    }


#region MeshMethods
    void CreateIndices(int xlong, int ylong){
        int cumm  = 0;
        int basic = 0;
        for(int i = 0; i < xlong-1; i++){
            for(int j = 0; j<ylong; j++){
                if(j == ylong-1){
                    basic++;
                    continue;
                } 
                triangles[cumm++] = basic;
                triangles[cumm++] = basic+1;
                triangles[cumm++] = basic+xlong;


                triangles[cumm++] = basic+xlong+1;
                triangles[cumm++] = basic+xlong;
                triangles[cumm++] = basic+1;
                basic += 1;
            }
        }
    }

    void AttachMesh(){
        _mesh.Clear();
        _mesh.vertices = vertices;
        _mesh.uv = uvs;
        _mesh.triangles = triangles;
        _mesh.colors32 = colors;
        _mesh.Optimize();
        _mesh.RecalculateNormals();
        _mesh.RecalculateBounds();
        
        MeshFilter filter = gameObject.GetComponent<MeshFilter>();
        filter.mesh = _mesh;
    }

    void UnAttachMesh(){
        gameObject.GetComponent<MeshFilter>().mesh = null;
    }
    
    void AttachMaterial(Material mat){
        
        MeshRenderer renderer = gameObject.GetComponent<MeshRenderer>();
        renderer.material = mat;
    }
#endregion

    float GetNoiseValue(int option, int x, int y){
        float val = 0;
        switch(option){
            case 1:
                val = (float)p1.GetValue(x,0,y);
                break;
            case 2:
                val = (float)p2.GetValue(x,0,y);
                break;
            case 3:
                val = (float)p3.GetValue(x,0,y);
                break;
            case 4:
                val = (float)buildingp.GetValue(x,0,y);
                break;
            default:
                val = (float)p1.GetValue(x,0,y) * (float)p2.GetValue(x,0,y) * opAlpha + (1f-opAlpha) * (float)p3.GetValue(x,0,y);
                break;
        }
        return val;
    }

    void GenerateTerrain(int option){
        _mesh.Clear();
        for(int i = 0; i < xlength; i++){
            for(int j = 0; j<ylength; j++){
                float ycoord = GetNoiseValue(option,i,j);
                //GameObject cube = Instantiate(basic,new Vector3(i,ycoord,j),Quaternion.identity);
                float height = Map(0,mapMax,-1,1,ycoord);
                vertices[xlength*i+j] = new Vector3(i,height,j);
                uvs[xlength*i+j] = new Vector2(i / (float)xlength, j / (float)ylength);
                colors[xlength*i+j] = Color32.Lerp(Color.black, Color.green, ycoord);
                max = Mathf.Max(height,max);
                //changeColor(cube,ycoord,1.5f,1f,.5f);
            }
        }
        CreateIndices(xlength,ylength);

        AttachMesh();

        AttachMaterial(source);

        Debug.Log(max);
    }

    public void setSeed(int s){
        seed = s;
    }
    public int getSeed(){
        return seed;
    }


#region NoiseParams
    void initPerlin1(){
        p1 = new Perlin();
        p1.Frequency = .02f;
        p1.Lacunarity = 2;
        p1.OctaveCount = 3;
        p1.Persistence = .3f;
        p1.Seed = this.seed;
    }

    void initPerlin2(){
        p2 = new Perlin();
        p2.Frequency = .06f;
        p2.Lacunarity = 2;
        p2.OctaveCount = 3;
        p2.Persistence = .10f;
        p2.Seed = this.seed;
    }
    void initPerlin3(){
        p3 = new Perlin();
        p3.Frequency = .04f;
        p3.Lacunarity = 2;
        p3.OctaveCount = 5;
        p3.Persistence = .5f;
        p3.Seed = this.seed;
    }
    void initBuildingPerlin(){
        buildingp = new Perlin();
        buildingp.Frequency = .14f;
        buildingp.Lacunarity = 2;
        buildingp.OctaveCount = 3;
        buildingp.Persistence = .3f;
        buildingp.Seed = this.seed;
    }

#endregion

    float Map(float min, float max, float omin, float omax, float value)
     {
         return Mathf.Lerp(min, max, Mathf.InverseLerp(omin, omax, value));
     }
          private static float FastFloor(double f)
     {
         return (f >= 0.0f ? (int)f : (int)f - 1);
     }

}
