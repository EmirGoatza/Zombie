using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class DeadState : State
{   public float timer = 1;
    private float time;
    public StateManager manager;
    public override State RunCurrentState()
    {   
        if(time >= timer)
        Destroy(manager.gameObject);
        else 
        time+=Time.deltaTime;
        return this;
    }
}
