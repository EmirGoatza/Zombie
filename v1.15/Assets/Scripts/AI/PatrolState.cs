using UnityEngine;
using UnityEngine.AI;

public class PatrolState : State {

    [Header("State Settings")]
    public float patrolRange = 5;
    public float chaseRange = 10;
    public float patrolSpeed = 0.5f;
    Vector3 walkPoint;
    bool walkPointSet;

    public bool canSeeThePlayer = false;
    public bool stopPatrol = false;
    
    [Header("Other States")]
    public IdleState idleState;
    public ChaseState chaseState;

    [Header("References")]
    public NavMeshAgent navMeshAgent;
    public LayerMask whatIsGround, whatIsPlayer;


    public override State RunCurrentState(){
        canSeeThePlayer = Physics.CheckSphere(transform.position, chaseRange, whatIsPlayer);
        
        if(!canSeeThePlayer) Patroling();

        if(canSeeThePlayer){
            return chaseState;
        }
        else if(stopPatrol){
            return idleState;
        }
        else {
            return this;
        }
    }

    private void Patroling(){
        if (!walkPointSet) SearchWalkPoint();
        
        navMeshAgent.speed = patrolSpeed;

        if (walkPointSet)
            navMeshAgent.SetDestination(walkPoint);

        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        if (distanceToWalkPoint.magnitude < 0.5f){
            walkPointSet = false;
            stopPatrol = true;
            Invoke(nameof(ResetState),0.1f);
        }
    }

    private void SearchWalkPoint(){
        float randomZ = Random.Range(-patrolRange, patrolRange);
        float randomX = Random.Range(-patrolRange, patrolRange);

        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        if (Physics.Raycast(walkPoint, -transform.up, 2f, whatIsGround))
            walkPointSet = true;
    }

    private void ResetState(){
        canSeeThePlayer = false;
        stopPatrol = false;
    }
}
