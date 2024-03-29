using UnityEngine;
using UnityEngine.AI;

public class ChaseState : State {

    [Header("State Settings")]
    public float chaseSpeed = 1.5f;
    public float loseTrackRange = 15;
    public float attackRange = 1.5f;
    public new AudioSource audio;
    public bool isChasing = false ;

    public bool isInAttackRange;
    public bool hasLostTrackOfThePlayer;
    
    [Header("Other States")]
    public IdleState idleState;
    public AttackState attackState;

    [Header("References")]
    public NavMeshAgent navMeshAgent;
    public Transform player;
    public LayerMask whatIsPlayer;

    public override State RunCurrentState(){

        if(isChasing == false) {
            audio.Play();
            isChasing = true;
        }
        
        hasLostTrackOfThePlayer = !Physics.CheckSphere(transform.position,loseTrackRange,whatIsPlayer);

        isInAttackRange = Physics.CheckSphere(transform.position,attackRange,whatIsPlayer);

        if(!hasLostTrackOfThePlayer) Chase();

        if(isInAttackRange){
            return attackState;
        }
        else if(hasLostTrackOfThePlayer){
            StopChasing();
            return idleState;
        }
        else {
            return this;
        }
    }

    private void Chase(){
        navMeshAgent.speed = chaseSpeed;
        if(player)
        navMeshAgent.SetDestination(player.position);
    }

    private void StopChasing(){
        navMeshAgent.SetDestination(transform.position);
        isChasing = false;
    }
}
