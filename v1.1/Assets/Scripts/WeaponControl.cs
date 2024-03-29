using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class WeaponControl : MonoBehaviour
{
    [Header("References")]
    public Animator anim;

    public RayCastWeapon weapon;

    private float mouseX;
    int isAimingParam = Animator.StringToHash("isAiming");

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if(Input.GetMouseButtonDown(1))
            anim.SetBool(isAimingParam, true);
            

        if(Input.GetMouseButtonUp(1))
            anim.SetBool(isAimingParam, false);


        if(Input.GetMouseButtonDown(0)){
            weapon.StartFiring();
        }

        if(weapon.isFiring){
            weapon.UpdateFiring(Time.deltaTime);
        }
        weapon.UpdateBullet(Time.deltaTime);
        if(Input.GetMouseButtonUp(0)){
            weapon.StopFiring();
        }
        if (Input.GetKeyDown(KeyCode.R) || (Input.GetKeyDown(KeyCode.Mouse0) && weapon.bulletsLeft == 0)){
            weapon.TryReload();
        } 

            
    }
}