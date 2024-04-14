using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class logo_arme : MonoBehaviour
{
    public GameObject revolver;
    public GameObject m1;
    public GameObject PM;

    // Start is called before the first frame update
    void Start()
    {
        revolver.SetActive(true);
        m1.SetActive(false);
        PM.SetActive(false);
    }

    public void ChangerImage(RayCastWeapon.weaponType WT){
        if(WT==RayCastWeapon.weaponType.Revolver){
            revolver.SetActive(true);
            m1.SetActive(false);
            PM.SetActive(false);
        }
        if(WT==RayCastWeapon.weaponType.M1){
            revolver.SetActive(false);
            m1.SetActive(true);
            PM.SetActive(false);
        }
        if(WT==RayCastWeapon.weaponType.PM){
            revolver.SetActive(false);
            m1.SetActive(false);
            PM.SetActive(true);
        }
    }
}