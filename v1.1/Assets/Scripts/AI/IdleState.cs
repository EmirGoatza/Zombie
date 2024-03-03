using UnityEngine;

public class IdleState : State{

    [Header("State Settings")]
    public float idleDuration = 3;
    public float chaseRange = 10;
    float timer = 0;

    public bool canSeeThePlayer = false;
    public bool startPatrol = false;
    
    [Header("Other States")]
    public PatrolState patrolState;
    public ChaseState chaseState;

    [Header("References")]
    public LayerMask whatIsPlayer;

    public override State RunCurrentState(){

        canSeeThePlayer = Physics.CheckSphere(transform.position, chaseRange, whatIsPlayer);

        timer += Time.deltaTime;

        if(timer >= idleDuration && !canSeeThePlayer){
            startPatrol = true;
            Invoke(nameof(ResetState),0.1f);
        }

        if(canSeeThePlayer){
            return chaseState;
        }
        else if(startPatrol){
            return patrolState;
        }
        else {
            return this;
        }
    }

    private void ResetState(){
        canSeeThePlayer = false;
        startPatrol = false;
        timer = 0;
    }
}
