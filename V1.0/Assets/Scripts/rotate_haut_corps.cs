using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rotate_haut_corps : MonoBehaviour
{
    public Transform hautDuCorps;
    public Transform arme;

    void Update()
    {
            float angle = Vector3.Dot(hautDuCorps.forward, arme.forward);
            float angle2 = Mathf.Acos(angle);
            float valeur = angle2/3f;

            float angle3 = angle2 * Mathf.Rad2Deg;

            if(angle3 < -50 || angle3 > 50)
                hautDuCorps.Rotate(0, valeur, 0);
    }
}
