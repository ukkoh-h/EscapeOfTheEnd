using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TheDoom : MonoBehaviour
{

    // Doom wall variables
    public Rigidbody doomRb;
    public float baseSpeed = 10;
    public float accelaration;

    public UIManager UIManager;


    void Start()
    {
        doomRb = GetComponent<Rigidbody>();
        accelaration = 0;
    }

    
    void FixedUpdate()
    {
        // Makes The Doom move
        doomRb.AddForce(0, 0, baseSpeed * accelaration);
        accelaration = accelaration + 0.01f;

    }

    // When The Doom Collides with player = Game Over!
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Player")
        {
            UIManager.GameOver();
            Debug.Log("Game Over");
        }
        
    }


}
