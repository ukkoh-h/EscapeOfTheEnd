using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TheDoom : MonoBehaviour
{
    // Doom wall variables
    public Rigidbody doomRb;
    public float baseSpeed = 10;
    public float accelaration;

    
    void Start()
    {
        doomRb = GetComponent<Rigidbody>();
        accelaration = 0;
    }

    
    void FixedUpdate()
    {
        doomRb.AddForce(0, 0, baseSpeed * accelaration);
        accelaration = accelaration + 0.01f;

    }


}
