using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TheDoom : MonoBehaviour
{

    // Doom wall variables
    public Rigidbody doomRb;
    public GameObject theDoom;
    public GameObject DoomStartingPosition;
    public float baseSpeed = 10;
    public float accelaration;
    public float currentSpeed;

    public UIManager UIManager;


    void Start()
    {
        doomRb = GetComponent<Rigidbody>();
    }

    
    void Update()
    {
        // Makes The Doom move
        DoomAccelaration();

        calculateCurrentSpeed();

    }

    // When The Doom Collides with player = Game Over!
    private void OnTriggerEnter(Collider collision)
    {
        //Doom checkaa nyt tagin sen sijaan, että tarkistaa nimens
        if (collision.gameObject.CompareTag("Player"))
        {
            
            PinjaLogicScript.LogicScript.GameOver();
            Debug.Log("Game Over");
        }
        
    }

    // Calculates doom accelaration
    private void DoomAccelaration()
    {
        if(PauseManager.GameIsPaused == false)
        {
            float distance = Vector3.Distance(DoomStartingPosition.transform.position, theDoom.transform.position);

            if (distance <= 200f)
            {
                accelaration = accelaration + 0.001f;
            }
            else if (distance >= 201f && distance <= 500f)
            {
                accelaration = accelaration + 0.002f;
            }
            else
            {
                accelaration = accelaration + 0.003f;
            }

            doomRb.AddForce(0, 0, (baseSpeed + accelaration) * Time.deltaTime);
        }
        
        
    }

    public void calculateCurrentSpeed()
    {
        currentSpeed = (baseSpeed + accelaration) * Time.deltaTime;
    }


}
