using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class CharacterAiming : MonoBehaviour
{
    public float turnSpeed = 15;
    public float aimDuration = 0.3f;
    public Rig aimLayer;
    public Camera mainCamera;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    void FixedUpdate() {
        float yCamera = mainCamera.transform.rotation.eulerAngles.y;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0,yCamera,0), turnSpeed * Time.fixedDeltaTime);
    }

    // Update is called once per frame
    void Update()
    {
        // if (Input.GetMouseButton(1)){
        //     aimLayer.weight += Time.deltaTime / aimDuration;
        // }

        // else {
        //     aimLayer.weight -= Time.deltaTime / aimDuration;
        // }
        aimLayer.weight = 1.0f;
    }
}
