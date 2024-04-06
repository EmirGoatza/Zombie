using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class DeadState : State
{   public float timer = 1;
    public new AudioSource audio;
    public bool AudioPlayed = false;
    
    private float time;
    public StateManager manager;

    public RessourcePlayer player;
    public override State RunCurrentState()
    {   
        player.gagner_argent(100);
        if(!AudioPlayed){
            audio.Play();
            AudioPlayed = true;
        }
        if(time >= timer) {
            Destroy(manager.gameObject);
        }
        else
            time+=Time.deltaTime;
        return this;
    }
}
