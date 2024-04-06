using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootProjectile : MonoBehaviour
{
    public Transform SpawnPoint;
    public Transform DirToShoot;
    public GameObject Projectile;
    public float ProjectileSpeed;


    void Update(){

        if(Input.GetMouseButtonDown(0)){
            var bullet = Instantiate(Projectile, SpawnPoint.position, SpawnPoint.rotation);
            bullet.GetComponent<Rigidbody>().velocity = DirToShoot.forward * ProjectileSpeed;
        }

    }

}
