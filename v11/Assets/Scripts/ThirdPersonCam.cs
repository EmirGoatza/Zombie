using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class ThirdPersonCam : MonoBehaviour
{
    [Header("References")]
    public Animator anim;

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
            
    }
}