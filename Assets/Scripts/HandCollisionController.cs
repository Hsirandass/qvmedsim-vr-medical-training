using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandCollisionController : MonoBehaviour
{
    SkinnedMeshRenderer meshRenderer;

    private void Start()
    {
        meshRenderer = GetComponent<SkinnedMeshRenderer>();
        if (meshRenderer == null)
        {
            Debug.LogError("MeshRenderer not found on the GameObject!");
        }
        else
        {
            Debug.Log("Mesh Renderer is working.");
        }
    }

    private void OnParticleCollision(GameObject other)
    {
        if (other.CompareTag("soup"))
        {
            Debug.Log("Particle system 'soup' collided");
            if (meshRenderer != null)
            {
                // Set to RGB(15, 166, 107)
                meshRenderer.material.color = new Color(15 / 255f, 166 / 255f, 107 / 255f);
            }
        }
        if (other.CompareTag("water"))
        {
            Debug.Log("Particle system 'WATER' collided");
            if (meshRenderer != null)
            {
                // Set to RGB(103, 166, 245)
                meshRenderer.material.color = new Color(103 / 255f, 166 / 255f, 245 / 255f);
            }
        }
    }
}
