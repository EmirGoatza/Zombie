using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RessourcePlayer : MonoBehaviour
{   public new AudioSource audio; 
    public AudioSource audioMort;
    private PlayerMovement player_mouvement;

    ActiveWeapon wp;
    
    public float vie;
    public float vie_max = 100;
    public int argent = 1000;
    public int score = 0;

    public RayCastWeapon Revolver;
    public RayCastWeapon M1;
    public RayCastWeapon PM;

    float time = 0;
    public float cd_argent_passif = 5f;
    public int argent_passif = 50;


    public void gagner_revolver(){
        RayCastWeapon newWp = Instantiate(Revolver);
        wp.EquipWeapon(newWp);
    }

    public void gagner_M1(){
        RayCastWeapon newWp = Instantiate(M1);
        wp.EquipWeapon(newWp);
    }

    public void gagner_PM(){
        RayCastWeapon newWp = Instantiate(PM);
        wp.EquipWeapon(newWp);
    }

    public void gagner_argent(int n){
        argent += n;
        score += n;
    }

    public void perdre_argent(int n){
        argent -= n;
    }

    
    public void perdre_vie(float degat){

        audio.Play();
        Debug.Log("aie");

        vie -= degat;
    }

    public void gagner_vie(float v){
        vie += v;
    }
    
    public void Set_max_vie(){
        vie = vie_max;
    }

    public void gagner_vitesse(float duree_buff){
        player_mouvement.moveSpeed *= 2;
        Invoke("reset_speed", duree_buff);
    }

    private void reset_speed(){
        player_mouvement.moveSpeed /= 2;
    }

    void Start(){
        Set_max_vie();
        player_mouvement = GetComponent<PlayerMovement>();
        wp = GetComponent<ActiveWeapon>();
        //gagner_revolver();
    }

    void gagner_argent_passif(){
        gagner_argent(argent_passif);
    }

    void Update(){
        if(vie <= 0){
            audioMort.Play();
            SceneManager.LoadScene("MainMenu");
        }
        if(vie > vie_max){
             Set_max_vie();
        }
        time += Time.deltaTime;
        if(time >= cd_argent_passif){
            time = 0;
            gagner_argent_passif();
        }
    }
}
