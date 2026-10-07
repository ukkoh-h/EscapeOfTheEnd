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
    // public float currentSpeed;
    [SerializeField] AnimationCurve doomCurve;
    public float doomCurrentTime;
    public float doomPreEvaluatedPosition;
    public float doomEvaluatedPosition;
    public float doomTravelSpeed;
    public float doomMaxDistance;

    public UIManager UIManager;


    void Start()
    {
        doomRb = GetComponent<Rigidbody>();
    }

    
    void Update()
    {
        // Makes The Doom move
        //DoomAccelaration();
        doomCurrentTime += Time.deltaTime;
        doomPreEvaluatedPosition = doomCurrentTime * doomTravelSpeed;
        doomEvaluatedPosition = doomCurve.Evaluate(doomPreEvaluatedPosition);
        Vector3 doomNewPosition = new Vector3(0f, 0f, doomEvaluatedPosition * doomMaxDistance);

        theDoom.transform.position = doomNewPosition;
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
  /*  private void DoomAccelaration()
    {
        if(PauseManager.GameIsPaused == false)
        {
            float distance = Vector3.Distance(DoomStartingPosition.transform.position, theDoom.transform.position);

            accelaration = accelaration + 0.001f;
          
            doomRb.AddForce(0, 0, (baseSpeed + accelaration) * Time.deltaTime);
        }
        
      //  currentSpeed = (baseSpeed + accelaration) * Time.deltaTime;
    } */


}
