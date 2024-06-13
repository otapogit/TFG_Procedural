using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LibNoise.Generator;

public class Test : MonoBehaviour
{
    public GameObject basic;

    public int xlength,ylength;
    //public float NoiseScale;
    //public float NoiseScale2;
    //public float latency;
    //public float heightDiff;
    float max;
    public int seed;
    public Material source;
    Perlin p1,p2,p3;
    public GameObject parent;


    Mesh _mesh;
    Vector3[] vertices;
    Color32[] colors;
    Vector2[] uvs;
    int[] triangles;
    Texture2D uTexture;

    // Start is called before the first frame update
    void Start()
    {
        
        _mesh = new Mesh{
            name = "aAAA"
        };
        vertices = new Vector3[xlength*ylength];
        uvs = new Vector2[xlength*ylength];
        triangles = new int[(xlength-1)*(ylength-1)*6];
        colors = new Color32[xlength*ylength];
        max = 0;
        //createParent();
        initPerlin1();
        initPerlin2();
        initPerlin3();
        Generatep1();
        //Generatep2();
        //Generatep3();
        //Generatep1();
    }


    void Update(){
        Graphics.DrawMesh(_mesh, Vector3.zero, Quaternion.identity, source, 0);
    }


    void createParent(){
        parent = new GameObject();
    }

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
            default:
                val = (float)(p1.GetValue(x,0,y) + p2.GetValue(x,0,y) +p3.GetValue(x,0,y))/3f;
                break;
        }
        return val;
    }

#region Single Generators
    void Generatep1(){
        _mesh.Clear();
        for(int i = 0; i < xlength; i++){
            for(int j = 0; j<ylength; j++){
                //Debug.Log(p1.GetValue(i,0,j));
                float ycoord = GetNoiseValue(3,i,j);
                //GameObject cube = Instantiate(basic,new Vector3(i,ycoord,j),Quaternion.identity);
                float height = Map(0,15,-1,1,ycoord);
                vertices[xlength*i+j] = new Vector3(i,height,j);
                uvs[xlength*i+j] = new Vector2(i / (float)xlength, j / (float)ylength);
                colors[xlength*i+j] = Color32.Lerp(Color.black, Color.green, ycoord);
                max = Mathf.Max(ycoord,max);
                //changeColor(cube,ycoord,1.5f,1f,.5f);
            }
        }
        CreateIndices(xlength,ylength);

        AttachMesh();

        AttachMaterial(source);

        Debug.Log(max);
    }

    void Generatep2(){
        for(int i = 0; i < xlength; i++){
            for(int j = 0; j<xlength; j++){
                //Debug.Log(p1.GetValue(i,0,j));
                float ycoord = (float)p2.GetValue(i,0,j);
                GameObject cube = Instantiate(basic,new Vector3(i,ycoord,j),Quaternion.identity);
                max = Mathf.Max(ycoord,max);
                changeColor(cube,ycoord,.6f,1.5f,.3f);
            }
        }
        Debug.Log(max);
    }
    
    void Generatep3(){
        for(int i = 0; i < xlength; i++){
            for(int j = 0; j<xlength; j++){
                //Debug.Log(p1.GetValue(i,0,j));
                float ycoord = (float)p3.GetValue(i,0,j);
                GameObject cube = Instantiate(basic,new Vector3(i,ycoord,j),Quaternion.identity);
                max = Mathf.Max(ycoord,max);
                changeColor(cube,ycoord,.6f,2f,.3f);
            }
        }
        Debug.Log(max);
    }
    ///
#endregion

        void Generatep12(){
        for(int i = 0; i < xlength; i++){
            for(int j = 0; j<xlength; j++){
                //Debug.Log(p1.GetValue(i,0,j));
                float ycoord1 = (float)p1.GetValue(i,0,j);
                float ycoord2 = (float)p2.GetValue(i,0,j);
                float ycoord = (ycoord1 + ycoord2) /2f; 

                //Fastfloor use for minecraft
                float height = Map(0,20,-1,1,ycoord);

                GameObject cube = Instantiate(basic,new Vector3(i,height,j),Quaternion.identity);
                cube.transform.parent = parent.transform;
                max = Mathf.Max(ycoord,max);
                changeColor(cube,ycoord,.6f,1.5f,.3f);
            }
        }
        Debug.Log(max);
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

#endregion

#region miscMehtods
    void changeColor(GameObject whateverGameObject, float value, float scaleR, float scaleG, float scaleB){
        Color whateverColor = new Color(scaleR*value,scaleG*value,scaleB*value,1);
        
        MeshRenderer gameObjectRenderer = whateverGameObject.GetComponent<MeshRenderer>();
        
        Material newMaterial = new Material(source);
        
        newMaterial.color = whateverColor;
        gameObjectRenderer.material = newMaterial ;

    }
    float Map(float min, float max, float omin, float omax, float value)
     {
         return Mathf.Lerp(min, max, Mathf.InverseLerp(omin, omax, value));
     }
          private static float FastFloor(double f)
     {
         return (f >= 0.0f ? (int)f : (int)f - 1);
     }

    /*
        Frequency es como de gordas son las ondas
        Lacunarity dejalo en 2 trust me bro
        Octave es cuantos ruidos se ponen uno sobre otro
        Persistence es cuanto mas impactan las siguientes capas ael ruido

        /// Initializes a new instance of Perlin.
        /// </summary>
        /// <param name="frequency">The frequency of the first octave.</param>
        /// <param name="lacunarity">The lacunarity of the perlin noise.</param>
        /// <param name="persistence">The persistence of the perlin noise.</param>
        /// <param name="octaves">The number of octaves of the perlin noise.</param>
        /// <param name="seed">The seed of the perlin noise.</param>
        /// <param name="quality">The quality of the perlin noise.</param>
        public Perlin(double frequency, double lacunarity, double persistence, int octaves, int seed,
            QualityMode quality)
    */

    /*
    void Update(){
        if(Input.GetKeyDown(KeyCode.K)&& !destroyed){
            for(int i = 0; i < xlength; i++){
                for(int j = 0; j<xlength; j++){
                    Destroy(Cubes[i*xlength + j]);
                    destroyed = true;
                }
            }
        }
        if(Input.GetKeyDown(KeyCode.L)){
            Generate();
            destroyed = false;
        }
    }
    void Generate(){
        for(int i = 0; i < xlength; i++){
            for(int j = 0; j<xlength; j++){
                float ycoord = Mathf.PerlinNoise(i*NoiseScale*latency,j*NoiseScale*latency);
                ycoord += Mathf.PerlinNoise(i*NoiseScale2*latency,j*NoiseScale2*latency);
                Instantiate(basic,new Vector3(i,ycoord*heightDiff/2f,j),Quaternion.identity);
                max = Mathf.Max(ycoord,max);
            }
        }
        Debug.Log(max);
    }*/
#endregion
}
