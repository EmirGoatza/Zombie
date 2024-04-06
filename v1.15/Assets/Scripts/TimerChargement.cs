using UnityEngine.UI;
using UnityEngine;

public class TimerChargement : MonoBehaviour
{
    public ActiveWeapon weapon_controller;
    public Image remplissage;
    public GameObject Ext;
    public GameObject Int;
    public GameObject Mid;
    float temps_reload;
    float temps_ajout;

    void Start ()
    {
        remplissage.fillAmount=0;
    }

    public void update_temps(){
        temps_reload=weapon_controller.weapon.reloadTime;
        temps_ajout= (1/temps_reload)/50;
    }

    void FixedUpdate()
    {   

        if(weapon_controller.weapon.reloading){
            Mid.SetActive(true);
            Ext.SetActive(true);
            Int.SetActive(true);
            remplissage.fillAmount += temps_ajout;
        }
        else{
            remplissage.fillAmount=0;
            Mid.SetActive(false);
            Ext.SetActive(false);
            Int.SetActive(false);
        }
    }
}
