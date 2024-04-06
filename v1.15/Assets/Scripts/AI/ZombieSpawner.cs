using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ZombieSpawner : MonoBehaviour {
    public List<Transform> spawnLocations = new List<Transform>();
    List<bool> spawnLocationsActives = new List<bool>();
    public int nombreZombieActifsPossible = 2;
    public int nombreZombieActifs = 0;

    public GameObject Zombie;
    public Transform Player;
    public LayerMask whatIsPlayer;
    public LayerMask whatIsGround;
    public RessourcePlayer player_health;

    public void Start(){
        for(int i = 0; i < spawnLocations.Count; i++){
            spawnLocationsActives.Add(false);
        }

        for(int i = 0; i < nombreZombieActifsPossible; i++){
            SpawnZombie();
        }


    }

    public void Update(){
        if(nombreZombieActifs < nombreZombieActifsPossible){
            SpawnZombie();
        }
    }

    private void SpawnZombie(){
        int spawn = UnityEngine.Random.Range(0,spawnLocations.Count-1);
        if(!spawnLocationsActives[spawn]){
            GameObject z = Instantiate(Zombie,spawnLocations[spawn].position,Quaternion.identity);
            z.GetComponentInChildren<IdleState>().whatIsPlayer = whatIsPlayer;
            z.GetComponentInChildren<PatrolState>().whatIsPlayer = whatIsPlayer;
            z.GetComponentInChildren<PatrolState>().whatIsGround = whatIsGround;
            z.GetComponentInChildren<ChaseState>().player = Player;
            z.GetComponentInChildren<ChaseState>().whatIsPlayer = whatIsPlayer;
            z.GetComponentInChildren<AttackState>().player = Player;
            z.GetComponentInChildren<AttackState>().whatIsPlayer = whatIsPlayer;
            z.GetComponentInChildren<AttackState>().whatIsGround = whatIsGround;
            z.GetComponentInChildren<AttackState>().player_health = player_health;
            spawnLocationsActives[spawn] = true;
            Invoke(nameof(SpawnOk),1);
            nombreZombieActifs++;
        }   
    }
    private void SpawnOk(){
        for(int i = 0; i < spawnLocations.Count; i++){
            spawnLocationsActives[i]=false;
        }
    }
}