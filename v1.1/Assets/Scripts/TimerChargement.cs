using UnityEngine.UI;
using UnityEngine;

public class TimerChargement : MonoBehaviour
{
    public GameObject arme;
    public Image remplissage;
    public GameObject Ext;
    public GameObject Int;
    public GameObject Mid;
    float temps_reload;
    float temps_ajout;

    void Start ()
    {
        temps_reload=arme.GetComponent<BRAAA>().reloadTime;
        temps_ajout= (1/temps_reload)/50;
        remplissage.fillAmount=0;
    }

    void FixedUpdate()
    {   
        if(arme.GetComponent<BRAAA>().reloading){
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
