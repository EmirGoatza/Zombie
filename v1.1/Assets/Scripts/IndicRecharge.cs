using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class IndicRecharge : MonoBehaviour
{   
    public GameObject Arme;
    public TextMeshProUGUI rechargerText;

    void Update()
    {
        if(Arme.GetComponent<BRAAA>().bulletsLeft == 0){
            rechargerText.text = "RECHARGER : R";
        }
        else{
            rechargerText.text = "";
        }
    }
}
