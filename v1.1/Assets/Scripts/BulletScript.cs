using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    void OnCollisionEnter(Collision collision){
        Debug.Log("aplayaaaaaaaa");
        if(collision.gameObject.tag == "monstre") {
            collision.gameObject.GetComponent<ZombieAI>().TakeDamage(50);
        }
        Destroy(gameObject);
    }
}
