using UnityEngine;

public class Player_movement : MonoBehaviour
{
    public Rigidbody rb;
    public Transform player;
    Stattit Statscript;
    


    public float health = 100f;
    public float maxReverseSpeed = 8f;
    public float deceleration = 10f;
    public float rotationSpeed = 60f;

    private float currentSpeed = 0f;



    private void Start()
    {
        Statscript = GameObject.FindGameObjectWithTag("statit").GetComponent <Stattit>();
    }

    void FixedUpdate()
    {
        bool isPressingForward = Input.GetKey("w");
        bool isPressingBackward = Input.GetKey("s");

        float targetSpeed = 0f;
        float currentRate = deceleration;

        bool isMovingForward = currentSpeed > 0.05f;
        bool isMovingBackward = currentSpeed < -0.05f;

   
        if (isPressingForward)
        {
            if (isMovingBackward)
            {
                targetSpeed = 0f;
                currentRate = Stattit.instance.brakeForce;
            }
            else
            {
                targetSpeed = Stattit.instance.maxSpeed;
                currentRate = Stattit.instance.acceleration;
            }
        }
        else if (isPressingBackward)
        {
            if (isMovingForward)
            {
                targetSpeed = 0f;
                currentRate = Stattit.instance.brakeForce;
            }
            else
            {
                targetSpeed = -maxReverseSpeed;
                currentRate = Stattit.instance.acceleration;
            }
        }


        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, currentRate * Time.fixedDeltaTime);

        transform.Translate(Vector3.forward * currentSpeed * Time.fixedDeltaTime);


        if (Mathf.Abs(currentSpeed) > 0.1f)
        {
            float directionMultiplier = (currentSpeed < 0f) ? -1f : 1f;

            if (Input.GetKey("d"))
            {
                Vector3 rotationRight = new Vector3(0, rotationSpeed * directionMultiplier, 0);
                Quaternion deltaRotationRight = Quaternion.Euler(rotationRight * Time.fixedDeltaTime);
                rb.MoveRotation(rb.rotation * deltaRotationRight);
            }
            if (Input.GetKey("a"))
            {
                Vector3 rotationLeft = new Vector3(0, -rotationSpeed * directionMultiplier, 0);
                Quaternion deltaRotationLeft = Quaternion.Euler(rotationLeft * Time.fixedDeltaTime);
                rb.MoveRotation(rb.rotation * deltaRotationLeft);
            }
        }
        else
        {
            rb.angularVelocity = Vector3.zero;
        }
       
    }
    public void Speed(float multiplier)
    {
        Stattit.instance.maxSpeed += Stattit.instance.maxSpeed * multiplier;
    }
    public void Accelerationmult(float multiplier) 
    {
        Stattit.instance.acceleration += multiplier;
    }
}
