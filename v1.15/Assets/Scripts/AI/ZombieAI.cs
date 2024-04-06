
using UnityEngine;
using UnityEngine.AI;


public class ZombieAI : MonoBehaviour{
    public ZombieSpawner spawner;
    public StateManager manager;
    public Animator anim;
    public new GameObject audio;

    private NavMeshAgent agent;

    public AttackState atk;

    public float health;


    private void Awake()
    {
        spawner = GameObject.Find("Spawn").GetComponent<ZombieSpawner>();
        agent = GetComponent<NavMeshAgent>();
       
    }

    public void Update() {
        anim.SetFloat("speed",agent.speed);
        /*if (manager.currentState == atk){
            anim.SetBool("isAttacking",true);
            agent.SetDestination(transform.position);
            agent.speed = 0;
        }
            
        else
            anim.SetBool("isAttacking",false);*/
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
       

        if (health <= 0){
            anim.enabled = false;
            DestroyEnemy();
            Invoke(nameof(DecrementSpawn),2.5f);
        } 
        else{
                 Instantiate(audio,transform.position,Quaternion.identity);
        }
    }
    private void DestroyEnemy(){
        manager.mort = true;
        anim.SetBool("isDead",true);
        agent.SetDestination(transform.position);
        agent.speed = 0;
    }
    private void DecrementSpawn(){
        spawner.nombreZombieActifs--;
    }
   
}
