using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MunitionsATH : MonoBehaviour
{   
    int nbMunActuel;
    int tailleChargeur;
    public WeaponControl weapon_controller;
    public TextMeshProUGUI munText;
    public GameObject Player;
    float vie_actuelle;
    float vie_max;
    public Image barre;

    void Update()
    {   
        nbMunActuel = weapon_controller.weapon.bulletsLeft;
        tailleChargeur = weapon_controller.weapon.magazineSize;
        munText.text = nbMunActuel + " / " + tailleChargeur;
        vie_actuelle = Player.GetComponent<HealthPlayer>().vie;
        vie_max = Player.GetComponent<HealthPlayer>().vie_max;
        barre.fillAmount = vie_actuelle/vie_max;
    }
}
