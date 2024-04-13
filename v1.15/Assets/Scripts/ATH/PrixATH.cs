using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PrixATH : MonoBehaviour
{
    int prix;
    public InteractControl interact;
    public TextMeshProUGUI prixText;

    void Update()
    {   
        if(interact.aimingBuff && interact.buffComponent != null){
            prix = interact.buffComponent.prix;
            prixText.text = prix + "$";
        }else{
            prixText.text = "";
        }
    }
}
