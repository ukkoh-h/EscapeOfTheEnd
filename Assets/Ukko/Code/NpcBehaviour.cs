using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//https://hobbyistcoder.com/2020/08/28/a-simple-2d-waypoint-ai-car-driving-system-in-unity/
//https://github.com/taha7ussein007/AICarRace2D/blob/master/Assets/Scripts/TrackLapTrigger.cs
//2d driving game unity github

public class Player : MonoBehaviour
{
    public float acceleration = 0.3f;
	public float steering = 4.0f;
    //public float speed;
    public List<GameObject> wayPoints;
    Vector3 target;

    private void Start()
    {
        WaypointTrigger();
    }

    private void Update()
    {
        Debug.Log(target);
        Debug.Log(wayPoints[0].transform.position);
        SteerTowardsTarget();
        if(Mathf.Abs(wayPoints[0].transform.position.z - transform.position.z) < 1)
        {
            wayPoints.RemoveAt(0);
            WaypointTrigger();
        }

		// always accelerate
		float velocity = GetComponent<Rigidbody>().linearVelocity.magnitude;
		velocity += acceleration;

        // apply car movement
        GetComponent<Rigidbody>().linearVelocity = transform.right * velocity;
        //GetComponent<Rigidbody>().angularVelocity = 0.0f;
        //transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
    public void WaypointTrigger() {

		// choose a target to drive towards
		target = Vector3.Lerp(wayPoints[0].transform.position - wayPoints[0].transform.right, 
		                      /*wayPoints[0].*/transform.position + /*wayPoints[0].*/transform.right, 
		                      Random.value);
	}
    private void SteerTowardsTarget ()
	{
		Vector2 towardNextTrigger = target - transform.position;
		float targetRot = Vector2.Angle (Vector2.right, towardNextTrigger);
		if (towardNextTrigger.y < 0.0f) {
			targetRot = -targetRot;
		}
		float rot = Mathf.MoveTowardsAngle (transform.localEulerAngles.z, targetRot, steering);
		transform.eulerAngles = new Vector3 (0.0f, 0.0f, rot);
	}
}