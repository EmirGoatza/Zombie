
using UnityEngine;
using UnityEngine.AI;


public class ZombieAI : MonoBehaviour{
    public ZombieSpawner spawner;
    public StateManager manager;
    public Animator anim;
    public ArgentGestion joueur;

    private NavMeshAgent agent;

    public AttackState atk;

    public float health;

    private bool est_mort;

    private void Awake()
    {
        spawner = GameObject.Find("Spawn").GetComponent<ZombieSpawner>();
        agent = GetComponent<NavMeshAgent>();
        joueur = GameObject.Find("Player").GetComponent<ArgentGestion>();
        est_mort = false;
       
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
        
        if (health <= 0 && !est_mort){
            est_mort = true;
            DestroyEnemy();
            joueur.argent += 100;
            joueur.score_final += 100;
            Debug.Log("Joueur argent"+joueur.argent);
            Invoke(nameof(DecrementSpawn),2.5f);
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
