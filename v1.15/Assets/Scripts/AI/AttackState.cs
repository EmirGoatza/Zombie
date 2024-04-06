using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.AI;

public class AttackState : State {
    [Header("State Settings")]
    public float timeBetweenAttacks = 2;
    public float attackRange = 1.5f;
    bool isInAttackRange = true;
    bool canAttack = true;
    public float damage = 25;

    [Header("Other States")]
    public IdleState idleState;
    public ChaseState chaseState;

    [Header("References")]
    public NavMeshAgent navMeshAgent;
    public Transform player;
    public LayerMask whatIsGround, whatIsPlayer;
    public RessourcePlayer player_health;


    public Animator anim;

    public override State RunCurrentState(){
        isInAttackRange = Physics.CheckSphere(transform.position,attackRange,whatIsPlayer);
        if(isInAttackRange) {
            Attack();
            return this;
        }
        else{
            return chaseState;
        }
    }

    private void Attack(){
        navMeshAgent.SetDestination(transform.position);
        transform.LookAt(player);

        if (canAttack)
        {
            anim.SetBool("isAttacking",true);
            Invoke(nameof(atq),0.5f);
            canAttack = false;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    private void atq(){
        player_health.perdre_vie(damage);
    }

    private void ResetAttack(){
        canAttack = true;
        anim.SetBool("isAttacking",false);
    }
}
