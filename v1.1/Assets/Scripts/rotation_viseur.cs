using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class rotationtarget : MonoBehaviour
{
    public Transform target = default;
    public Transform hautDuCorps = default;
    
    public float vitesseRotation = 1f;
    private Vector3 quaternion;
    public float vitesseJambe = 2f;

    // Start is called before the first frame update
    void Start()
    {
        //quaternion = transform.position.forward;
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null) {

            Vector3 direction = target.position - hautDuCorps.position;
            Quaternion rotationToTarget = Quaternion.LookRotation(direction);
            hautDuCorps.rotation = Quaternion.Slerp(hautDuCorps.rotation, rotationToTarget, vitesseRotation * 10f);

            float angle = Vector3.Dot(hautDuCorps.forward, transform.forward);
            float angle2 = Mathf.Acos(angle);
            float angle3 = angle2 * Mathf.Rad2Deg;

            if (angle3 > 50 || angle3 < -50){ 
                Vector3 direction2 = new Vector3 (direction.x, 0f, direction.z);
                quaternion = direction2;
            }
            Quaternion rotationToTarget2 = Quaternion.LookRotation(quaternion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotationToTarget2, Time.deltaTime * vitesseJambe );
        }
    }
}
