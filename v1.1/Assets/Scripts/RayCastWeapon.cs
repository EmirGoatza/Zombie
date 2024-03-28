using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEditor.ProjectWindowCallback;
using UnityEngine;

public class RayCastWeapon : MonoBehaviour
{
    class Bullet{
        public float time;
        public Vector3 initPos;
        public Vector3 initVelo;
        public TrailRenderer tracer;
    }



    public int fireRate = 25;
    float accumulatedTime;
    public float bulletSpeed = 100.0f;
    public float bulletDrop = 0.0f;
    List<Bullet> bullets = new List<Bullet>();
    public float maxliftime = 3.0f; 


    public bool isFiring = false;
    public ParticleSystem MuzzleFlash;
    public Transform RaycastOrigin;
    public Transform RaycastDestination;
    public ParticleSystem HitEffect;
    public ParticleSystem ZombieHitEffect;
    public TrailRenderer tracerEffect;
    //public AudioSource audio; 
    public GameObject audio;


    Ray ray;
    RaycastHit hitinfo;

    Bullet CreateBullet(Vector3 position, Vector3 velocity){
        Bullet bullet = new Bullet();
        bullet.initPos = position;
        bullet.initVelo = velocity;
        bullet.time = 0.0f;
        bullet.tracer = Instantiate(tracerEffect, position, Quaternion.identity);
        Instantiate(audio, position, Quaternion.identity);
        bullet.tracer.AddPosition(position);
        
        return bullet;
    }

    Vector3 GetPos(Bullet bullet){
        Vector3 gravity = Vector3.down * bulletDrop;
        return bullet.initPos + bullet.initVelo * bullet.time + 0.5f * gravity * bullet.time * bullet.time;
    }



    public void StartFiring()
    {
        isFiring = true;

        accumulatedTime = 0.0f;
        FireBullet();
    }

    public void UpdateFiring(float deltaTime){
        accumulatedTime += deltaTime;
        float fireInterval = 1.0f/fireRate;
        while(accumulatedTime >= 0){
            FireBullet();
            accumulatedTime -= fireInterval;
        }


    }

    public void UpdateBullet(float deltaTime){
        SimulateBullets(deltaTime);
        DestroyBullets();
    }

    void SimulateBullets(float deltaTime){
        bullets.ForEach(bullet => {
            Vector3 p0 = GetPos(bullet);
            bullet.time += deltaTime;
            Vector3 p1 = GetPos(bullet);
            RaycastSegement(p0,p1,bullet);
        }); 
    }

    void DestroyBullets(){
        bullets.RemoveAll(bullet => bullet.time > maxliftime);
    }


    void RaycastSegement(Vector3 start, Vector3 stop, Bullet bullet){
        Vector3 direction = stop - start;
        float distance = direction.magnitude;
        ray.origin = start;
        ray.direction = direction;
        
        
        if (Physics.Raycast(ray, out hitinfo, distance)){
            //Debug.DrawLine(ray.origin, hitinfo.point, Color.red, 1.0f);
            HitEffect.transform.position = hitinfo.point;
            HitEffect.transform.forward = hitinfo.normal;
            ZombieHitEffect.transform.position = hitinfo.point;
            ZombieHitEffect.transform.forward = hitinfo.normal;
            
            GameObject touche = hitinfo.collider.gameObject;
            if(touche.tag == "monstre"){
                touche.GetComponent<ZombieAI>().TakeDamage(50);

                ZombieHitEffect.Emit(1);
            }else{
                HitEffect.Emit(1);
            }

            bullet.tracer.transform.position = hitinfo.point;
            bullet.time = maxliftime;
        }else{
            bullet.tracer.transform.position = stop;
        }
    }


    private void FireBullet()
    {
        MuzzleFlash.Emit(1);
        Vector3 velocity = (RaycastDestination.position - RaycastOrigin.position).normalized * bulletSpeed; 
        var bullet = CreateBullet(RaycastOrigin.position, velocity);
        bullets.Add(bullet);
        
    }

    public void StopFiring(){
        isFiring = false;
    }
}
