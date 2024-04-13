using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class InteractControl : MonoBehaviour
{
    [Header("References")]
    public Animator anim;

    public RayCastWeapon weapon;
    public bool aimingBuff = false;
    public Buff buffComponent;
    int isAimingParam = Animator.StringToHash("isAiming");


    public float interactionDistance = 5f;
    public KeyCode interactionKey = KeyCode.F;
    public LayerMask bufflayer;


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

        verif_interaction();
            
    }

    private void verif_interaction(){
        Vector3 rayOrigin = Camera.main.transform.position;
        Vector3 rayDirection = Camera.main.transform.forward;
        RaycastHit hitinfo;
        
        if (Physics.Raycast(rayOrigin, rayDirection, out hitinfo, interactionDistance, bufflayer)){
            GameObject touche = hitinfo.collider.gameObject;
            buffComponent = touche.GetComponent<Buff>();
            if(buffComponent != null){
                aimingBuff = true;
                if(Input.GetKeyDown(interactionKey))
                    buffComponent.Interact();
            }
        }else{
            aimingBuff = false;
        }
    }
}