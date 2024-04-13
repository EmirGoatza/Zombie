using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrosshairTarget : MonoBehaviour
{
    public Transform player;
    Camera mainCam;
    Ray ray;
    RaycastHit hitinfo;
    int minDistance;
    void Start()
    {
        mainCam = Camera.main;
        minDistance = (int)(player.position - mainCam.transform.position).magnitude;
    }

    // Update is called once per frame
    void Update()
    {
        ray.origin = mainCam.transform.position;
        ray.direction = mainCam.transform.forward;
        Physics.Raycast(ray, out hitinfo);
        if(hitinfo.distance >= minDistance)
            transform.position = hitinfo.point;
    }
}
