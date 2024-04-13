using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CopyPosition : MonoBehaviour
{
    
    public Transform transTarget;

    void Start(){
        transTarget = GameObject.Find("Player").transform;
    }
    void Update()
    {
        transform.position = transTarget.position;
        transform.rotation = transTarget.rotation;
    }
}
