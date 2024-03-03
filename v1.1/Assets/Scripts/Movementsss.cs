using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class Movementsss : MonoBehaviour {
   
    public float speed;

    public Transform cameraController;
    public bool useCameraDirection = true;
    
    void Start(){
        
    }

    void Update(){
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        Vector3 forward = new Vector3(cameraController.transform.forward.x,0,cameraController.transform.forward.z); 
        Vector3 right = new Vector3(cameraController.transform.right.x,0,cameraController.transform.right.z); 

        if(useCameraDirection){
            transform.Translate(verticalInput * speed * Time.deltaTime * forward);
            transform.Translate(horizontalInput * speed * Time.deltaTime * right);
        }
        else {
            transform.Translate(verticalInput * speed * Time.deltaTime * Vector3.forward);
            transform.Translate(horizontalInput * speed * Time.deltaTime * Vector3.right);
        }
        
    }
}
