using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gun_rota : MonoBehaviour
{
    public Transform target = default;

    void Update()
    {
        transform.LookAt(target);
    }
}
