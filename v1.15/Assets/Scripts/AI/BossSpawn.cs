using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossSpawn : MonoBehaviour
{
    public WaveZombieSpawner wzs;
    public GameObject boss;
    private bool a_spawn = false;

    void Update()
    {
        if(wzs.wave == wzs.waveZombieNumber.Count-1){
            if(boss != null)
            {
                boss.SetActive(true);
                a_spawn=true;
            }
        }
        if(a_spawn && boss == null && wzs.wave > wzs.waveZombieNumber.Count-1){
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene("You win");
        }
    }
}
