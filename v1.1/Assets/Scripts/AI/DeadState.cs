using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class DeadState : State
{   public float timer = 1;
    public new AudioSource audio;
    public bool nsj = false;
    
    private float time;
    public StateManager manager;
    public override State RunCurrentState()
    {   
        if(nsj == false) {
            audio.Play();
            nsj = true;
        }
        if(time >= timer) {
            
        Destroy(manager.gameObject);
        }
       
        else 
        time+=Time.deltaTime;
        return this;
    }
}
