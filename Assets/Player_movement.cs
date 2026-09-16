using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Player_movement : MonoBehaviour
{
    public Rigidbody rb;
    public int speed = 1;
    public int Rotationspeed = 1;

    private Vector3 movment;
  void Start()
    {

    }

    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            movment = transform.forward * speed;
            movment = new Vector3(movment.x, rb.linearVelocity.y, movment.z);
            rb.linearVelocity = movment;

            if (Input.GetKey(KeyCode.A))
            {
                rb.angularVelocity = new Vector3(0, -Rotationspeed, 0);
            }
            else if (Input.GetKey(KeyCode.D))
            {
                rb.angularVelocity = new Vector3(0, Rotationspeed, 0);
            }

            else 
            {
                rb.angularVelocity = new Vector3(0, 0, 0);
            }
            
                
            
        }
        else if (Input.GetKey(KeyCode.S))
        {
            movment = transform.forward * speed;
            movment = new Vector3(movment.x, rb.linearVelocity.y, movment.z);
            rb.linearVelocity = -movment;

            if (Input.GetKey(KeyCode.A))
            {
                rb.angularVelocity = new Vector3(0, Rotationspeed, 0);
            }
            else if (Input.GetKey(KeyCode.D))
            {
                rb.angularVelocity = new Vector3(0, -Rotationspeed, 0);
            }

            else
            {
                rb.angularVelocity = new Vector3(0, 0, 0);
            }



        }
        else
        {
        rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        }
    }
}