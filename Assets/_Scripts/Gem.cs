using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gem : MonoBehaviour
{
    public string gemColorName = "";
    public Material material;
    private Color originalColor;
    

    private void Start() {
        originalColor = material.GetColor("_EmissionColor");

        material.SetColor("_EmissionColor", Color.black);
    }

    public void ChangeEmission(bool isEmitting)
    {
        if (isEmitting) {
            material.SetColor("_EmissionColor", originalColor);
        } else {
            material.SetColor("_EmissionColor", Color.black);
        }
    }
}
