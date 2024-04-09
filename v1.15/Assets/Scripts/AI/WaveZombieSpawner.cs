using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveZombieSpawner : MonoBehaviour {
    
    public List<Transform> spawnLocations = new List<Transform>();
    List<bool> canSpawn;
    float spawnCooldown = 1f;

    public int wave = 0;
    public List<int> waveZombieNumber = new List<int>();
    public int spawnedZombie = 0;
    public int eliminatedZombie = 0; 
    public bool nextWave = false;
    public int VieBase = 100;
    public int VieBonus = 150;
    public int degatBase = 30;
    public int degatBonus = 10;

    public float timerBetweenWaves = 5f;
    public float time;
    
    public GameObject zombiePrefab; 
    public Transform player;

    private void Start(){
        canSpawn = new List<bool>();
        for(int i = 0; i < spawnLocations.Count; i++){
            canSpawn.Add(true);
        }
    }

    private void Update(){
        time += Time.deltaTime;
        for(int i = 0; i < waveZombieNumber.Count; i++){
            if(i == wave){
                    if(spawnedZombie < waveZombieNumber[i]){
                    Spawn();
                }

                if(eliminatedZombie >= waveZombieNumber[i]){
                    if(!nextWave){
                        time = 0;
                        nextWave = true;
                    }
                }

                if(nextWave && time >= timerBetweenWaves){
                    wave++;
                    spawnedZombie = 0;
                    eliminatedZombie = 0;
                    nextWave = false;
                }
            }
        }
    }

    private void Spawn(){
        int location = Random.Range(0,spawnLocations.Count-1);
        if(canSpawn[location]){
            GameObject zombie = Instantiate(zombiePrefab,spawnLocations[location].position,Quaternion.identity);
            ZombieAI ai = zombie.GetComponent<ZombieAI>();
            ai.player = player;
            ai.spawner = this;
            canSpawn[location] = false;
            spawnedZombie++;
            Invoke("ResetSpawn",spawnCooldown);
            ai.health = VieBase + wave*VieBonus;
            ai.Degats = degatBase + wave*degatBonus;
        }
    }

    private void ResetSpawn(){
        for(int i = 0; i < canSpawn.Count; i++){
            canSpawn[i] = true;
        }
    }

    public void EliminateZombie(){
        eliminatedZombie++;
    }
    
}
