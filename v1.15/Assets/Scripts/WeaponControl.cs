using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class WeaponControl : MonoBehaviour
{
    [Header("References")]
    public Animator anim;

    public RayCastWeapon weapon;

    int isAimingParam = Animator.StringToHash("isAiming");


    public float interactionDistance = 5f;
    public KeyCode interactionKey = KeyCode.F;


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
        if (Input.GetKeyDown(interactionKey)){
            Vector3 rayOrigin = Camera.main.transform.position;
            Vector3 rayDirection = Camera.main.transform.forward;
            RaycastHit hitinfo;
            
            if (Physics.Raycast(rayOrigin, rayDirection, out hitinfo, interactionDistance)){
                GameObject touche = hitinfo.collider.gameObject;
                 Debug.Log("raycast oui : " + touche.tag);
                if(touche.tag == "buff"){
                    touche.GetComponent<Buff>().Interact();
                }
            }
        }
    }
}