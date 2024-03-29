using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HealthPlayer : MonoBehaviour
{   public new AudioSource audio; 
    public AudioSource audioMort;
    
    public float vie;
    public float vie_max = 100;
    
    public void perdre_vie(float degat){

        audio.Play();
        Debug.Log("aie");

        vie -= degat;
    }
    
    void Start(){
        vie = vie_max;
    }

    void Update(){
        if(vie <= 0){
            audioMort.Play();
            SceneManager.LoadScene("MainMenu");
        }
    }
}
