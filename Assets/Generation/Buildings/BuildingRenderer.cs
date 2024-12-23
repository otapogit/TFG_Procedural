using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingRenderer : MonoBehaviour
{
    public Transform floorPrefab;
    public Transform[] wallPrefab;
    public Transform[] roofPrefab;
    Transform bldgFolder;

    public float intervalWalls = .42f;
    public float intervalRoof = .8f;
    public float intervalVertical = .33f;

    public Color[] colorings;
    private Color owncolor;

    public Transform Render(Building bldg)
    {
        bldgFolder = new GameObject("Building").transform;
        owncolor = colorings[UnityEngine.Random.Range(0,colorings.Length)];
        foreach (Wing wing in bldg.Wings) {
            RenderWing(wing);
        }
        return bldgFolder;
    }

    private void RenderWing(Wing wing)
    {
        Transform wingFolder = new GameObject("Wing").transform;
        wingFolder.SetParent(bldgFolder);
        foreach (Level level in wing.Levels) {
            RenderLevel(level, wing, wingFolder);
        }
        RenderRoof(wing, wingFolder);
    }

    

    private void RenderLevel(Level level, Wing wing, Transform wingFolder)
    {
        Transform levelFolder = new GameObject("Level " + level.Height).transform;
        levelFolder.SetParent(wingFolder);
        for (int x = wing.Bounds.min.x; x < wing.Bounds.max.x; x++)
        {
            for (int y = wing.Bounds.min.y; y < wing.Bounds.max.y; y++)
            {
                PlaceFloor(x, y, level.Height, levelFolder);

                //south wall
                if (y == wing.Bounds.min.y) {
                    Transform wall = wallPrefab[(int)level.Walls[x - wing.Bounds.min.x]];
                    //Transform wall = wallPrefab[(int)UnityEngine.Random.Range(0,6)];
                    PlaceSouthWall(x, y, level.Height, levelFolder, wall);
                }

                //east wall
                if (x == wing.Bounds.min.x + wing.Bounds.size.x - 1) {
                    Transform wall = wallPrefab[(int)level.Walls[wing.Bounds.size.x + y - wing.Bounds.min.y]];
                    //Transform wall = wallPrefab[(int)UnityEngine.Random.Range(0,6)];
                    PlaceEastWall(x, y, level.Height, levelFolder, wall);
                }

                //north wall
                if (y == wing.Bounds.min.y + wing.Bounds.size.y - 1)
                {
                    Transform wall = wallPrefab[(int)level.Walls[wing.Bounds.size.x * 2 + wing.Bounds.size.y - (x - wing.Bounds.min.x + 1)]];
                    //Transform wall = wallPrefab[(int)UnityEngine.Random.Range(0,6)];
                    PlaceNorthWall(x, y, level.Height, levelFolder, wall);
                }

                //west wall
                if (x == wing.Bounds.min.x)
                {
                    Transform wall = wallPrefab[(int)level.Walls[(wing.Bounds.size.x + wing.Bounds.size.y) * 2 - (y - wing.Bounds.min.y + 1)]];
                    //Transform wall = wallPrefab[(int)UnityEngine.Random.Range(0,6)  ];
                    PlaceWestWall(x, y, level.Height, levelFolder, wall);
                }


            }
        }
    }

    private void PlaceFloor(int x, int y, int level, Transform levelFolder)
    {
        Transform f = Instantiate(floorPrefab, levelFolder.TransformPoint(new Vector3(x * +intervalRoof, 0f + level * intervalVertical, y * +intervalRoof)), Quaternion.identity);
        f.SetParent(levelFolder);
        
    }

    private void PlaceSouthWall(int x, int y, int level, Transform levelFolder, Transform wall)
    {
        Transform w = Instantiate(
            wall, 
            levelFolder.TransformPoint(
                new Vector3(
                    x * +intervalRoof,
                    level * intervalVertical + 0.01f,
                    y * +intervalRoof -intervalWalls
                    )
                ),
            Quaternion.Euler(0, 0, 0));
        w.GetComponent<MeshRenderer>().material.color = owncolor;
        w.SetParent(levelFolder);
    }

    private void PlaceEastWall(int x, int y, int level, Transform levelFolder, Transform wall)
    {
        Transform w = Instantiate(
            wall,
            levelFolder.TransformPoint(
                new Vector3(
                    x * +intervalRoof + intervalWalls,
                    level * intervalVertical + 0.01f,
                    y * +intervalRoof
                    )
                ),
            Quaternion.Euler(0, 90, 0));
        w.GetComponent<MeshRenderer>().material.color = owncolor;
        w.SetParent(levelFolder);
    }

    private void PlaceNorthWall(int x, int y, int level, Transform levelFolder, Transform wall)
    {
        Transform w = Instantiate(
            wall,
            levelFolder.TransformPoint(
                new Vector3(
                    x * +intervalRoof,
                    level * intervalVertical + 0.01f,
                    y * +intervalRoof + intervalWalls
                    )
                ),
            Quaternion.Euler(0, 0, 0));
        w.GetComponent<MeshRenderer>().material.color = owncolor;
        w.SetParent(levelFolder);
    }

    private void PlaceWestWall(int x, int y, int level, Transform levelFolder, Transform wall)
    {
        Transform w = Instantiate(
            wall,
            levelFolder.TransformPoint(
                new Vector3(
                    x * +intervalRoof-intervalWalls,
                    level * intervalVertical + 0.01f,
                    y * +intervalRoof
                    )
                ),
            Quaternion.Euler(0, 90, 0));
        w.GetComponent<MeshRenderer>().material.color = owncolor;
        w.SetParent(levelFolder);
    }

    private void RenderRoof(Wing wing, Transform wingFolder)
    {
        for (int x = wing.Bounds.min.x; x < wing.Bounds.max.x; x++)
        {
            for (int y = wing.Bounds.min.y; y < wing.Bounds.max.y; y++)
            {
                PlaceRoof(x, y, wing.Levels.Length, wingFolder, wing.GetRoof.Type);
            }
        }
    }

    private void PlaceRoof(int x, int y, int level, Transform wingFolder, RoofType type)
    {
        Transform r;
        r = Instantiate(
            roofPrefab[(int)type],
            wingFolder.TransformPoint(
                new Vector3(
                        x * +intervalRoof ,
                        level * intervalVertical,
                        y * +intervalRoof 
                    )
                ),
            Quaternion.Euler(0f,rotationOffset[UnityEngine.Random.Range(0,4)], 0f)
            );
        r.GetComponent<MeshRenderer>().material.color = owncolor;
        r.SetParent(wingFolder);
    }

    float[] rotationOffset = {
        0f, 90f, 180f, 270f
    };
}

