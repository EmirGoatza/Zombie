using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DesacObjectCam : MonoBehaviour
{
public Transform playerTransform;
    private Renderer[] cachedRenderers;
    public float activationDistance = 10f;

    private void Start()
    {
        if (playerTransform == null)
        {
            Debug.LogError("Player transform not assigned!");
            return;
        }
        cachedRenderers = FindObjectsOfType<Renderer>();
    }

    private void Update()
    {
        if (cachedRenderers == null || cachedRenderers.Length == 0)
        {
            return;
        }

        if (playerTransform == null)
        {
            Debug.LogError("Player transform not assigned!");
            return;
        }

        Vector3 cameraToPlayer = playerTransform.position - transform.position;
        RaycastHit[] hits = Physics.RaycastAll(transform.position, cameraToPlayer, cameraToPlayer.magnitude);

        foreach (RaycastHit hit in hits)
        {
            Renderer renderer = hit.collider.GetComponent<Renderer>();
            if (renderer != null && ArrayContains(cachedRenderers, renderer))
            {
                if (Vector3.Distance(hit.collider.transform.position, transform.position) <= activationDistance)
                {
                    renderer.enabled = false;
                }
                else
                {
                    renderer.enabled = true;
                }
            }
        }
    }
    private bool ArrayContains<T>(T[] array, T element)
    {
        for (int i = 0; i < array.Length; i++)
        {
            if (EqualityComparer<T>.Default.Equals(array[i], element))
            {
                return true;
            }
        }
        return false;
    }
}
