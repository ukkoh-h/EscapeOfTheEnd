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
    private float maxSpeed = 5f;
    public int despawnPointFront = 70;
    public int despawnPointBack = 30;
    private float currentSpeed = 5f;
    private float turn;
    private NavMeshAgent navAgent;
    private bool start = true;
    private int carRoute;
    private int carNumb;
    //public float speed;
    public List<GameObject> wayPoints;
    public GameObject carBody;
    public GameObject smoke;
    public GameObject exhaust;
    //public GameObject dangerClose;
    private Vector3 target;
    public NpcSpawner spawner;
    private Transform player;
    public bool shutDown;
    public bool collidedWithPlayer;
    private bool collisionSpeedBoost;
    private bool firstReact = true;
    private bool offRoad;
    private bool checkingForDanger;
    private bool dangerCooldown;
    private bool drilled;
    private bool hasAura;
    //private Rigidbody rb;
    private float roll;


    private void Start()
    {
        if (wayPoints.Count>0)WaypointTrigger();
        navAgent = GetComponent<NavMeshAgent>();
        //navAgent.speed = maxSpeed;
        //rb = GetComponent<Rigidbody>();
        //wayPoints = spawner.GetWaypoints(carRoute);
    }

    private void Update()
    {
        if(Physics.Raycast(transform.position, transform.forward, 3f)&&firstReact)
        {
            firstReact=false;
            RouteSwitch();
            //Debug.Log("something ahead");
        }
        if (player != null)
        {
            if(player.position.z-transform.position.z>despawnPointBack||transform.position.z-player.position.z>despawnPointFront) Despawn();
        }
        if (drilled&&!shutDown)
        {
            player.GetComponent<Player_movement>().GainNitro(15);
            //Debug.Log("drilled");
            collidedWithPlayer = true;
            shutDown = true;
        }
        if (wayPoints.Count>0) {
            //if (target==null)WaypointTrigger();
            if(wayPoints[0].transform.position.z - transform.position.z < 1||wayPoints[0]==null)
            {
                wayPoints.RemoveAt(0);
                if(!shutDown)WaypointTrigger();
            }
            SteerTowardsTarget();

            if (shutDown)
            {
                maxSpeed = 0;
                if(collidedWithPlayer)navAgent.speed = 1;else navAgent.speed = maxSpeed;
                //currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, 1000f * Time.fixedDeltaTime);
                smoke.SetActive(true);
                exhaust.SetActive(false);
            }

            if (start)
            {
                currentSpeed = maxSpeed;
                start = false;
            } else
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, acceleration * Time.deltaTime);
            }
            //rb.linearVelocity = transform.forward * currentSpeed/2;
            navAgent.speed = currentSpeed*2;
            //transform.Translate(Vector3.forward * currentSpeed * Time.fixedDeltaTime);
            //rb.AddForce(Vector3.forward * currentSpeed * Time.fixedDeltaTime);
        }

    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player")&&!collidedWithPlayer&&!shutDown) 
        {
            collidedWithPlayer=true;
            player.GetComponent<Player_movement>().GainNitro(10);
            //Debug.Log("nitro gained 10");
        }
        else if (collision.gameObject.CompareTag("movable")&&!collidedWithPlayer)
        {
            if(collision.gameObject.GetComponent<NpcBehaviour>().CollidedWithPlayerCheck())
            {
                player.GetComponent<Player_movement>().GainNitro(5);
                collidedWithPlayer=true;
                //Debug.Log("nitro gained 5");
            }
        }
        else if (collision.gameObject.CompareTag("DamageTest")) navAgent.Stop();
        shutDown = true;
    }
    public void WaypointTrigger() 
    {
        // choose a target to drive towards
        if (!shutDown)
        {
		    target = Vector3.Lerp(wayPoints[0].transform.position /*- wayPoints[0].transform.forward*/, 
		                            wayPoints[0].transform.position /*+ wayPoints[0].transform.forward*/, 
		                            Random.value);
        }
        else if (!drilled)
        {
            float turnDir=0;
            if (transform.position.z-player.position.z>=4.5&&!hasAura)turnDir = (10f+Random.Range(0,20)) * (Random.Range(0,2)*2-1);
            else if (transform.position.z-player.position.z>=3&&transform.position.x>player.position.x)turnDir =(10f+Random.Range(0,20))*-1;
            else if (transform.position.z-player.position.z>=3&&transform.position.x<player.position.x)turnDir =10f+Random.Range(0,20);
            else if (transform.position.x>player.position.x) turnDir =10f+Random.Range(0,20);
            else if (transform.position.x<player.position.x) turnDir =(10f+Random.Range(0,20))*-1;
            //Debug.Log(turnDir);
            target = new Vector3(transform.position.x + turnDir, 0, transform.position.z + Random.Range(10,40));
            //Debug.Log(transform.position.z-player.position.z);
        }
        else
        {
            StartCoroutine(WaitedTurnSequence());
        }
        //Debug.Log("Waypoint"+wayPoints[0].transform.position);
	}
    private void SteerTowardsTarget ()
	{
        //if(target.x>transform.position.x) turn = steering; else turn -= steering;
        //Vector3 rotation = new Vector3(0, turn * directionMultiplier, 0);
        //rb.MoveRotation(rb.rotation * deltaRotation);
		/*Vector2 towardNextTrigger = target - transform.position;
		float targetRot = Vector2.Angle (Vector2.right, towardNextTrigger);
		if (towardNextTrigger.x < 0.0f) {
			targetRot -= targetRot;
		}
		float rot = Mathf.MoveTowardsAngle (transform.localEulerAngles.y, targetRot, steering * Time.deltaTime);
		rb.MoveRotation(rb.rotation * Quaternion.Euler(new Vector3(0.0f, rot, 0.0f) * Time.fixedDeltaTime));*/
        navAgent.SetDestination(target);
        //Quaternion deltaRotation = Quaternion.Euler(rotation * Time.fixedDeltaTime);
	}
    public void AddWaypoint(GameObject waypoint)
    {
        wayPoints.Add(waypoint);
        firstReact = true;
        StartCoroutine(RollSequence());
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
        //Debug.Log(numb + "route");
    }
    public void UpdateAuraSitsuation()
    {
        hasAura = true;
    }
    public void StartUp(int route, int numb, float speed, List<GameObject> way, NpcSpawner spawn, Transform playerPos, bool aura)
    {
        carRoute = route;
        carNumb = numb;
        maxSpeed = speed;
        wayPoints = way;
        spawner = spawn;
        player = playerPos;
        hasAura = aura;
    }
    private void RouteSwitch()
    {
        spawner.RouteSwitch(carRoute, carNumb, gameObject);
        wayPoints = spawner.GetWaypoints(carRoute);
    }
    public void collisionBehind(float speed)
    {
        if(!collisionSpeedBoost)
        {
            if(speed>currentSpeed*2)currentSpeed += speed/2;else currentSpeed +=1;
            WaypointTrigger();
        }
        collisionSpeedBoost=true;
        checkingForDanger = false;
    }
    private IEnumerator RollSequence()
    {
        float timer = Random.Range(0,10);
        yield return new WaitForSeconds(timer);
        roll = Random.Range(0,11);
        if(roll==10)
        {
            //Debug.Log("rolled 10");
            RouteSwitch();
        }
    }
    private IEnumerator DangerCooldownSequence()
    {
        dangerCooldown = true;
        yield return new WaitForSeconds(1);
        dangerCooldown = false;
    }
    private IEnumerator DrillingSequence()
    {
        //Debug.Log("drilling started");
        yield return new WaitForSeconds(0.5f);
        drilled = true;
    }
    private IEnumerator WaitedTurnSequence()
    {
        yield return new WaitForSeconds(1);
        float turnDir=0;
        if (transform.position.z-player.position.z>=3&&transform.position.x>player.position.x)turnDir =10f+Random.Range(0,20);
        else if (transform.position.z-player.position.z>=3&&transform.position.x<player.position.x)turnDir =(10f+Random.Range(0,20))*-1;
        target = new Vector3(transform.position.x + turnDir, 0, transform.position.z + Random.Range(10,40));
    }
    private IEnumerator SlowDownSequence()
    {
        //Debug.Log("Geting Slowed");
        while (offRoad)
        {
            if (currentSpeed>maxSpeed/5)currentSpeed /= 1.5f;
            yield return new WaitForSeconds(0.1f);
        }
    }
    public void EnteredExitedOffroad(bool offroad)
    {
        offRoad=offroad;
        if(offroad)StartCoroutine(SlowDownSequence());
    }
    public void SetColor(Material color)
    {
        //color = new Color(Random.Range(0f,1f), Random.Range(0f,1f), Random.Range(0f,1f));
        carBody.GetComponent<MeshRenderer>().materials[0].color = color.color;
    }
    public void DangerCheck(bool entered)
    {
        if(entered&&!dangerCooldown)
        {
            checkingForDanger = true;
        }
        else if (checkingForDanger&&!dangerCooldown) 
        {
            player.GetComponent<Player_movement>().GainNitro(15);
            StartCoroutine(DangerCooldownSequence());
            //Debug.Log("nitro gained 15");
        }
    }
    public void WheelSpikeCheck(bool entered)
    {
        if (entered&&!drilled&&!shutDown)
        {
            StartCoroutine(DrillingSequence());
        }
        else
        {
            StopCoroutine(DrillingSequence());
            //Debug.Log("drill failed");
        }
    }
    public float speedCheck()
    {
        return currentSpeed;
    }
    public bool CollidedWithPlayerCheck()
    {
        return collidedWithPlayer;
    }
}