using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class IndicRecharge : MonoBehaviour
{   
    public WeaponControl weapon_controller;
    public TextMeshProUGUI rechargerText;

    void Update()
    {
        if(weapon_controller.weapon.bulletsLeft == 0 && !(weapon_controller.weapon.reloading)){
            rechargerText.text = "RECHARGER : R";
        }
        else{
            rechargerText.text = "";
        }
    }
}
