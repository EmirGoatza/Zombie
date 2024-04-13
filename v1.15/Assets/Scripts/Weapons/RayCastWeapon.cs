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
        public Vector3 initPos;
        public Vector3 initVelo;
        public TrailRenderer tracer;
    }

    public weaponType wt;
    public enum weaponType{
        Revolver,
        M1,
        PM
    }

    public int damage = 50;
    public float fireRate = 25.0f;
    public float bulletSpeed = 100.0f;
    public float bulletDrop = 0.0f;
    public float maxliftime = 10.0f; 
    public int bulletsLeft= 0;
    public int magazineSize = 30;
    public bool reloading = false;
    public float reloadTime = 1.5f;

    public AnimationClip weaponAnimation;
    
    public bool isFiring = false;
    public ParticleSystem MuzzleFlash;
    public Transform RaycastOrigin;
    public Transform RaycastDestination;
    public ParticleSystem HitEffect;
    public ParticleSystem ZombieHitEffect;
    public TrailRenderer tracerEffect;
    public AudioSource audioReload; 
    public new GameObject audio;
    public bool onCoolDown = false;
    Ray ray;
    RaycastHit hitinfo;

    public int cout_rechargement = 200;

    RessourcePlayer argent_player;

    void Start(){
        argent_player = GameObject.Find("Player").GetComponent<RessourcePlayer>();
    }

    Bullet CreateBullet(Vector3 position, Vector3 velocity){
        Bullet bullet = new Bullet();
        bullet.initPos = position;
        bullet.initVelo = velocity;
        bullet.tracer = Instantiate(tracerEffect, position, Quaternion.identity);
        Instantiate(audio, position, Quaternion.identity);
        bullet.tracer.AddPosition(position);
        
        return bullet;
    }

    public void StartFiring()
    {
        if(!onCoolDown){
            onCoolDown = true;
            FireBullet();
        }
    }


    void RaycastSegement(Vector3 start, Vector3 stop, Bullet bullet){
        Vector3 direction = stop - start;
        float distance = direction.magnitude + 100f;
        ray.origin = start;
        ray.direction = direction;
        
        if (Physics.Raycast(ray, out hitinfo, distance)){
            Debug.DrawLine(ray.origin, hitinfo.point, Color.red, 1.0f);
            HitEffect.transform.position = hitinfo.point;
            HitEffect.transform.forward = hitinfo.normal;
            ZombieHitEffect.transform.position = hitinfo.point;
            ZombieHitEffect.transform.forward = hitinfo.normal;
            
            GameObject touche = hitinfo.collider.gameObject;
            if(touche.tag == "monstre"){
                if(hitinfo.collider is SphereCollider){
                    touche.GetComponent<ZombieAI>().TakeDamage(damage * 2);
                }else{
                    touche.GetComponent<ZombieAI>().TakeDamage(damage);
                }
                    
                ZombieHitEffect.Emit(1);
            }
            else if(touche.tag != "colliderbox"){
                HitEffect.Emit(1);
            }
                bullet.tracer.transform.position = hitinfo.point;
        }else{
            bullet.tracer.transform.position = stop;
        }
    }

    private void FireBullet()
    {
        onCoolDown = true;
        if (!reloading && bulletsLeft > 0){
            MuzzleFlash.Emit(1);
            Vector3 velocity = (RaycastDestination.position - RaycastOrigin.position).normalized * bulletSpeed; 
            var bullet = CreateBullet(RaycastOrigin.position, velocity);
            RaycastSegement(bullet.initPos, RaycastDestination.position, bullet);
            bulletsLeft--;
        }
        Invoke(nameof(put_cd), 1/fireRate);
    }

    public void StopFiring(){
        isFiring = false;
    }

    public void put_cd(){
        onCoolDown = false;
    }
    public void TryReload(){
        if (bulletsLeft < magazineSize && !reloading && argent_player.perdre_argent(cout_rechargement)) Reload();
    }
    
    private void Reload()
    {
        reloading = true;
        audioReload.Play();
        Invoke("ReloadFinished", reloadTime);
    }
    private void ReloadFinished()
    {
        bulletsLeft = magazineSize;
        reloading = false;
    }

}