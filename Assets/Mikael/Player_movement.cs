using UnityEngine;

public class Player_movement : MonoBehaviour
{
    public Rigidbody rb;
    public Transform car;
    public float speed = 17f;
    public float rotationSpeed = 30f; 

    void FixedUpdate()
    {
        bool isMovingForward = Input.GetKey("w");
        bool isMovingBackward = Input.GetKey("s");
        bool isMoving = isMovingForward || isMovingBackward;

        
        if (isMovingForward)
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
        else if (isMovingBackward)
        {
            transform.Translate(Vector3.back * speed * Time.deltaTime);
        }

        //  kääntyminen auto liikkuu ainiostaan jos autto liikkuu
        if (isMoving)
        {
            // jos ajetaan taaksepäin käännetään ohjaus ympäri 
            float directionMultiplier = isMovingBackward ? -1f : 1f;

            if (Input.GetKey("d"))
            {
                Vector3 rotationRight = new Vector3(0, rotationSpeed * directionMultiplier, 0);
                Quaternion deltaRotationRight = Quaternion.Euler(rotationRight * Time.deltaTime);
                rb.MoveRotation(rb.rotation * deltaRotationRight);
            }
            if (Input.GetKey("a"))
            {
                Vector3 rotationLeft = new Vector3(0, -rotationSpeed * directionMultiplier, 0);
                Quaternion deltaRotationLeft = Quaternion.Euler(rotationLeft * Time.deltaTime);
                rb.MoveRotation(rb.rotation * deltaRotationLeft);
            }
        }
        else
        {
            // pysäytetään rotation kokonaan, kun auto ei liiku
            rb.angularVelocity = Vector3.zero;
        }
    }
}