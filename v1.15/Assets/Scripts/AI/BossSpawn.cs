using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class BossSpawn : MonoBehaviour
{
    public WaveZombieSpawner wzs;
    public GameObject boss;

    void Update()
    {
        if(wzs.wave == wzs.waveZombieNumber.Count-1){
            if(boss != null)
                boss.SetActive(true);
        }
    }
}
