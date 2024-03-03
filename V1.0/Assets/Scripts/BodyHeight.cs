using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BodyHeight : MonoBehaviour
{
    [Header("Character Foot")]
    public Transform[] arrIKS;
    int size;

    // Start is called before the first frame update
    void Start()
    {
        size = arrIKS.Length;
    }

    // Update is called once per frame
    void Update()
    {
        if (size == 2){
            float minHeight = Mathf.Min(arrIKS[0].transform.position.y, arrIKS[1].transform.position.y);
            Vector3 newPos = new Vector3(transform.position.x, minHeight, transform.position.z);
            transform.position = newPos;
        }
    }
}
