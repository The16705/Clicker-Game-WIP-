using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoverHighlight : MonoBehaviour
{
    public Material highlightMaterial;
    private Material originalMaterial;
    private Renderer objectRenderer;

    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        originalMaterial = objectRenderer.material;
    }

    void OnMouseEnter()
    {
        objectRenderer.material = highlightMaterial;
    }

    void OnMouseExit()
    {
        objectRenderer.material = originalMaterial;
    }
}
