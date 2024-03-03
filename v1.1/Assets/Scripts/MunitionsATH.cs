using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MunitionsATH : MonoBehaviour
{   
    int nbMunActuel;
    int tailleChargeur;
    public GameObject Arme;
    public TextMeshProUGUI munText;
    public GameObject Player;
    float vie_actuelle;
    float vie_max;
    public Image barre;

    void Update()
    {   
        nbMunActuel = Arme.GetComponent<BRAAA>().bulletsLeft;
        tailleChargeur = Arme.GetComponent<BRAAA>().magazineSize;
        munText.text = nbMunActuel + " / " + tailleChargeur;
        vie_actuelle = Player.GetComponent<HealthPlayer>().vie;
        vie_max = Player.GetComponent<HealthPlayer>().vie_max;
        barre.fillAmount = vie_actuelle/vie_max;
    }
}
