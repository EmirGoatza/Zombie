using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CopyPosition : MonoBehaviour
{
    
    public Transform transTarget;

    void Update()
    {
        transform.position = transTarget.position;
    }
}
