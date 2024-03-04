using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HealthPlayer : MonoBehaviour
{
    public float vie;
    public float vie_max = 100;
    
    public void perdre_vie(float degat){
        vie -= degat;
    }
    
    void Start(){
        vie = vie_max;
    }

    void Update(){
        if(vie <= 0){
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene("MainMenu");
        }
    }
}
