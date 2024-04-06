using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class CharacterAiming : MonoBehaviour
{

    public float aimDuration = 0.3f;
    public Rig aimLayer;

    // Start is called before the first frame update
    void Start()
    {
        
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
