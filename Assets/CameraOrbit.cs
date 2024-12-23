using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    private float moveSpeed = 10f;
    private float rotationSpeed = 500f;
    Vector3 localRot;
    public Transform Camera;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        /*if(Input.GetMouseButton(0)){
            MoveCam();
        }*/
        if( Input.GetMouseButton(1)){
            CamOrbit();
        }
        
    }

    void MoveCam(){
        if(Input.GetAxis("Mouse Y") != 0 || Input.GetAxis("Mouse X") != 0 ){
            float verticalInput = Input.GetAxis("Mouse Y") * moveSpeed * Time.deltaTime * Camera.forward.x;
            float horizontalInput = Input.GetAxis("Mouse X") * moveSpeed * Time.deltaTime * Camera.right.z;
            transform.Translate(new Vector3(horizontalInput,0,verticalInput));
        }
    }

    void CamOrbit(){
        if(Input.GetAxis("Mouse Y") != 0 || Input.GetAxis("Mouse X") != 0 ){
            //float verticalInput = Input.GetAxis("Mouse Y") * rotationSpeed * Time.deltaTime;
            float horizontalInput = Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;
            //transform.Rotate(Vector3.right, verticalInput);
            transform.Rotate(Vector3.up,horizontalInput, Space.World);
        }
    }
}
