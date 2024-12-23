using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraZoom : MonoBehaviour
{
    public float zoomLevel;
    private Vector3 ogPosition;
    public float sensitivity=1;
    public float maxZoom=150;

    void Start(){
        ogPosition = this.gameObject.transform.position;
    }

    void Update()
    {
        if(Input.mouseScrollDelta.y == 0) return;
        
        zoomLevel += Input.mouseScrollDelta.y * sensitivity;
        zoomLevel = Mathf.Clamp(zoomLevel, 0, maxZoom);
        if(zoomLevel >= maxZoom || zoomLevel == 0) return;
        ogPosition = this.gameObject.transform.position;
        transform.position = ogPosition + (transform.forward * Input.mouseScrollDelta.y * sensitivity);
    }
}
