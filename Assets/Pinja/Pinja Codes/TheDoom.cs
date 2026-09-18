using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TheDoom : MonoBehaviour
{

    // Doom wall variables
    public Rigidbody doomRb;
    public GameObject theDoom;
    public GameObject StartingPosition;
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
        DoomAccelaration();

    }

    // When The Doom Collides with player = Game Over!
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Player")
        {
            Time.timeScale = 0f;
            UIManager.GameOver();
            Debug.Log("Game Over");
        }
        
    }

    // Calculates doom accelaration
    private void DoomAccelaration()
    {
        float distance = Vector3.Distance(StartingPosition.transform.position, theDoom.transform.position);
        
        if (distance <= 50f)
        {
            accelaration = accelaration + 0.01f;
        }
        else if (distance >=51f && distance <= 100f)
        {
            accelaration = accelaration + 0.05f;
        }
        else
        {
            accelaration = accelaration + 0.010f;
        }

        doomRb.AddForce(0, 0, (baseSpeed + accelaration) * Time.deltaTime);

    }


}
