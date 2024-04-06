using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arme_au_sol : MonoBehaviour
{
    private GameObject joueur;
    private float distance_arme; 

    //Rajouter des gameObject pour ajouter des nouvelles armes
    public GameObject revolver;
    public GameObject pistolet_mitrailleur;
    public GameObject m1a1;

    void Start()
    {
        joueur = GameObject.Find("Player");
        activer_Revolver();
        distance_arme = 2f;

        //find_gameObject_weapon_start();
        
        if (gameObject.name=="M1A1_sol"){ //changer ici si on veut commencer avec une autre arme
            m1a1.SetActive(false);
            revolver.SetActive(true);
            pistolet_mitrailleur.SetActive(false);
        }
        
    }

    void FixedUpdate()
    {   
        Vector3 position_arme = transform.position;
        position_arme = new Vector3(position_arme.x , 0 , position_arme.z);

        Vector3 position_joueur = joueur.GetComponent<Transform>().position;
        position_joueur = new Vector3(position_joueur.x , 0 , position_joueur.z);;

        float distance = Vector3.Distance(position_arme, position_joueur);
        if (distance <= distance_arme && Input.GetKeyDown(KeyCode.E) && joueur.GetComponent<ArgentGestion>().argent >= 0) // a changer 0 par le prix de l'arme, rajouter une donnée prix
        {
            ChangerArme();
        }
    }

    void find_gameObject_weapon_start()
    {
        //Rajouter des gameObject find pour ajouter des nouvelles armes
        revolver = GameObject.Find("Revolver");
        pistolet_mitrailleur = GameObject.Find("Pistolet-Mitrailleur");
        m1a1 = GameObject.Find("M1A1");
    }

    void ChangerArme()
    {   
        //Rajouter des if pour ajouter de nouvelles armes
        if(gameObject.name=="Pistolet-Mitrailleur_sol"){
            activer_Pistolet_Mitrailleur();
        }else if (gameObject.name=="Revolver_sol"){
            activer_Revolver();
        }else if (gameObject.name=="M1A1_sol"){
            activer_M1A1();
        }
    }

    void activer_Pistolet_Mitrailleur()
    {
        pistolet_mitrailleur.SetActive(true);
        joueur.GetComponent<WeaponControl>().weapon = pistolet_mitrailleur.GetComponent<RayCastWeapon>();
        revolver.SetActive(false);
        m1a1.SetActive(false);
        Debug.Log("j'active la pm");
    }

    void activer_Revolver()
    {
        revolver.SetActive(true);
        joueur.GetComponent<WeaponControl>().weapon = revolver.GetComponent<RayCastWeapon>();
        pistolet_mitrailleur.SetActive(false);
        m1a1.SetActive(false);
        Debug.Log("j'active le revolver");
    }

    void activer_M1A1()
    {
        m1a1.SetActive(true);
        joueur.GetComponent<WeaponControl>().weapon = m1a1.GetComponent<RayCastWeapon>();
        revolver.SetActive(false);
        pistolet_mitrailleur.SetActive(false);
        Debug.Log("j'active la M1A1");
    }
}
