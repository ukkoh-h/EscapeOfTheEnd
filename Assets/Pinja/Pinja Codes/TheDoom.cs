using UnityEngine;

public class TheDoom : MonoBehaviour
{
    public Rigidbody doomRb;

    //private bool isMoving = false;
    
    void Start()
    {
        doomRb = GetComponent<Rigidbody>();
    }

    
    void FixedUpdate()
    {
        doomRb.linearVelocity = new Vector3(10, 0, 0);
        //isMoving = true;
    }
}
