using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor.Animations;
using Unity.VisualScripting;

public class ActiveWeapon : MonoBehaviour
{
    public Transform crossHairTarget;
    public UnityEngine.Animations.Rigging.Rig handIk;
    public Transform weaponParent;
    public RayCastWeapon weapon;
    public TimerChargement timer;
    public Transform wpLeftGrip;
    public Transform wpRightGrip;
    Animator anim;
    AnimatorOverrideController overrides;
    public GameObject RootAnimObj;

    bool isBuffed = false;
    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        Debug.Log("caca = " + anim);
        Debug.Log(anim);
        overrides = new AnimatorOverrideController(anim.runtimeAnimatorController);
        anim.runtimeAnimatorController = overrides;
        RayCastWeapon ExistingWeapon = GetComponentInChildren<RayCastWeapon>();
        if(ExistingWeapon){
            Debug.Log("existing weapon");
            EquipWeapon(ExistingWeapon);
        }
    }

    void Update()
    {
        if(weapon){
            if(Input.GetMouseButton(0)){
                weapon.StartFiring();
            }
            if(Input.GetMouseButtonUp(0)){
                weapon.StopFiring();
            }
            if (Input.GetKeyDown(KeyCode.R) || (Input.GetKeyDown(KeyCode.Mouse0) && weapon.bulletsLeft == 0)){
                weapon.TryReload();
            } 
        }else{
            handIk.weight = 0.0f;
            anim.SetLayerWeight(1, 0.0f);
        }
        
    }

    public void BuffDamage(){
            weapon.damage *= 2;
    }

    public void resetDamage(){
        isBuffed = false;
        weapon.damage = weapon.damage/2;
    }

    public void EquipWeapon(RayCastWeapon newWeapon){
        if(weapon){
            Destroy(weapon.gameObject);
        }
        weapon = newWeapon;
        timer.update_temps();
        weapon.RaycastDestination = crossHairTarget;
        weapon.transform.parent = weaponParent;
        weapon.transform.localPosition = new Vector3(0, 0, 0.5f);
        weapon.transform.localRotation = Quaternion.identity;
        handIk.weight = 1.0f;
        anim.SetLayerWeight(1, 1.0f);

        Invoke(nameof(SetAnimationDelayed), 0.001f);
       
    }

    void SetAnimationDelayed(){
        overrides["EMPTY"] = weapon.weaponAnimation;
    }

    [ContextMenu("save wp pose")]
    void SaveWeaponPose(){
        GameObjectRecorder recorder = new GameObjectRecorder(RootAnimObj);
        recorder.BindComponentsOfType<Transform>(weaponParent.gameObject, false);
        recorder.BindComponentsOfType<Transform>(wpLeftGrip.gameObject, false);
        recorder.BindComponentsOfType<Transform>(wpRightGrip.gameObject, false);
        recorder.TakeSnapshot(0.0f);
        recorder.SaveToClip(weapon.weaponAnimation);
    }

}
