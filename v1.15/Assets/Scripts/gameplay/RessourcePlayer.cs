using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RessourcePlayer : MonoBehaviour
{   
    public AudioSource sonDegat;
    public AudioSource sonHeal;
    public AudioSource sonBuff;
    public AudioSource sonDebuff;
    public AudioSource sonMort;
    public AudioSource sonMoney;
    public AudioSource sonEmpty;
    ActiveWeapon wp;
    
    public float vie;
    public float vie_max = 100;
    public int argent = 1000;
    public int score = 0;

    public RayCastWeapon Revolver;
    public RayCastWeapon M1;
    public RayCastWeapon PM;
    public GameObject HealEffect;
    public GameObject BuffEffect;
    public GameObject DebuffEffect;

    public int prix = 100;

    float time = 0;
    bool isBuffed = false;
    public float cd_argent_passif = 5f;
    public int argent_passif = 50;


    public void set_prix(int p){
        prix = p;
    }
    public void gagner_revolver(){
        if(wp.weapon.wt != RayCastWeapon.weaponType.Revolver){
            if(perdre_argent(prix)){
                RayCastWeapon newWp = Instantiate(Revolver);
                wp.EquipWeapon(newWp);
            }
        }
    }

    public void gagner_M1(){
        if(wp.weapon.wt != RayCastWeapon.weaponType.M1){
            if(perdre_argent(prix)){
                RayCastWeapon newWp = Instantiate(M1);
                wp.EquipWeapon(newWp);
            }
        }
    }

    public void gagner_PM(){
        if(wp.weapon.wt != RayCastWeapon.weaponType.PM){
            if(perdre_argent(prix)){
                RayCastWeapon newWp = Instantiate(PM);
                wp.EquipWeapon(newWp);
            }
        }
    }

    public void gagner_argent(int n){
        argent += n;
        score += n;
    }

    public bool perdre_argent(int n){
        if(argent >= n){
            sonMoney.Play();
            argent -= n;
            return true;
        }else{
            sonEmpty.Play();
            return false;
        }
    }

    public void perdre_vie(float degat){
        sonDegat.Play();
        vie -= degat;
    }

    public void gagner_vie(float v){
        if(vie < vie_max && perdre_argent(prix)){
            sonHeal.Play();
            GameObject effect = Instantiate(HealEffect, transform.position, transform.rotation);
            effect.transform.SetParent(transform);
            Debug.Log(HealEffect);
            vie += v;
        }
    }
    
    public void Set_max_vie(){
        vie = vie_max;
    }

    public void gagner_damage(float duree_buff){
        if(!isBuffed && perdre_argent(prix)){
            sonBuff.Play();
            isBuffed = true;
            GameObject effect = Instantiate(BuffEffect, transform.position, transform.rotation);
            effect.transform.SetParent(transform);
            wp.BuffDamage();
            Invoke(nameof(reset_damage),duree_buff);
        }
    }

    public void reset_damage(){
        sonDebuff.Play();
        isBuffed = false;
        GameObject effect = Instantiate(DebuffEffect, transform.position, transform.rotation);
        effect.transform.SetParent(transform);
        wp.resetDamage();
    }

    void Start(){
        Set_max_vie();
        wp = GetComponent<ActiveWeapon>();
    }

    void gagner_argent_passif(){
        gagner_argent(argent_passif);
    }

    void Update(){
        if(vie <= 0){
            sonMort.Play();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene("You lose");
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
