using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

//https://hobbyistcoder.com/2020/08/28/a-simple-2d-waypoint-ai-car-driving-system-in-unity/
//https://github.com/taha7ussein007/AICarRace2D/blob/master/Assets/Scripts/TrackLapTrigger.cs
//2d driving game unity github

public class NpcBehaviour: MonoBehaviour
{
    public float acceleration = 1f;
	public float steering = 40f;
    public float maxSpeed = 5f;
    public int despawnPointFront = 70;
    public int despawnPointBack = 30;
    private float currentSpeed = 5f;
    //private float turn;
    private NavMeshAgent navAgent;
    private bool start = true;
    private int carRoute;
    private int carNumb;
    //public float speed;
    public List<GameObject> wayPoints;
    private Vector3 target;
    public NpcSpawner spawner;
    private Transform player;
    public bool shutDown;
    private Rigidbody rb;


    private void Start()
    {
        if (wayPoints.Count>0)WaypointTrigger();
        navAgent = GetComponent<NavMeshAgent>();
        //navAgent.speed = maxSpeed;
        rb = GetComponent<Rigidbody>();
        //wayPoints = spawner.GetWaypoints(carRoute);
    }

    private void Update()
    {
        int roll = Random.Range(0,20);
        if(roll==20)RouteSwitch();
        if (player != null)
        {
            if(player.position.z-transform.position.z>despawnPointBack||transform.position.z-player.position.z>despawnPointFront) Despawn();
        }
        if (wayPoints.Count>0) {
            //if (target==null)WaypointTrigger();
            if(wayPoints[0].transform.position.z - transform.position.z < 1||wayPoints[0]==null)
            {
                wayPoints.RemoveAt(0);
                WaypointTrigger();
            }
            SteerTowardsTarget();

            if (shutDown)
            {
                maxSpeed = 0;
                navAgent.speed = maxSpeed;
            }

            if (start)
            {
                currentSpeed = maxSpeed;
                start = false;
            } else
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, acceleration * Time.fixedDeltaTime);
            }
            navAgent.speed = currentSpeed;
            //transform.Translate(Vector3.forward * currentSpeed * Time.fixedDeltaTime);
            //rb.MovePosition(rb.position + Vector3.forward * currentSpeed * Time.fixedDeltaTime);
        }

    }
    private void OnCollisionEnter(Collision collision)
    {
        shutDown = true;
        WaypointTrigger();
    }
    public void WaypointTrigger() 
    {
        // choose a target to drive towards
        if (!shutDown)
        {
		    target = Vector3.Lerp(wayPoints[0].transform.position - wayPoints[0].transform.forward, 
		                            wayPoints[0].transform.position + wayPoints[0].transform.forward, 
		                            Random.value);
        }
        else
        {
            float turnDir= 10f * (Random.Range(0,1)*2-1);
            target = new Vector3(transform.position.x + turnDir, transform.position.y, transform.position.z + 10);
        }
        //Debug.Log("Target"+target);
        //Debug.Log("Waypoint"+wayPoints[0].transform.position);
	}
    private void SteerTowardsTarget ()
	{
        //float directionMultiplier = (currentSpeed < 0f) ? -1f : 1f;

        //if(target.x>transform.position.x) turn = steering; else turn -= steering;

        //Vector3 rotation = new Vector3(0, turn * directionMultiplier, 0);
        //Quaternion deltaRotation = Quaternion.Euler(rotation * Time.fixedDeltaTime);
        //rb.MoveRotation(rb.rotation * deltaRotation);
		Vector2 towardNextTrigger = target - transform.position;
		float targetRot = Vector2.Angle (Vector2.right, towardNextTrigger);
		/*if (towardNextTrigger.x < 0.0f) {
			targetRot -= targetRot;
		}*/
		/*float rot = */Mathf.MoveTowardsAngle (transform.localEulerAngles.y, targetRot, steering * Time.deltaTime);
		//transform.eulerAngles = new Vector3 (0.0f, rot, 0.0f);
        navAgent.SetDestination(wayPoints[0].transform.position);
        //Quaternion deltaRotation = Quaternion.Euler(rotation * Time.fixedDeltaTime);
        //rb.MoveRotation(rb.rotation * deltaRotation);
	}
    public void AddWaypoint(GameObject waypoint)
    {
        wayPoints.Add(waypoint);
    }
    private void Despawn()
    {
        spawner.DespawnNotice(carRoute, carNumb);
        Destroy(gameObject);   
    }
    public void UpdateNumb(int numb)
    {
        carNumb = numb;
    }
    public void UpdateRoute(int numb)
    {
        carRoute = numb;
    }
    public void StartUp(int route, int numb, float speed, List<GameObject> way, NpcSpawner spawn, Transform playerPos)
    {
        carRoute = route;
        carNumb = numb;
        maxSpeed = speed;
        wayPoints = way;
        spawner = spawn;
        player = playerPos;
    }
    private void RouteSwitch()
    {
        spawner.RouteSwitch(carRoute, carNumb, gameObject);
        wayPoints = spawner.GetWaypoints(carRoute);
    }
}