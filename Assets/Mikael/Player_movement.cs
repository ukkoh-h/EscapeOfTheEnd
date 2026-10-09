using System.Collections;
using UnityEngine;

public class Player_movement : MonoBehaviour
{
    public Rigidbody rb;
    public Transform modelSpawnPoint;
    
    



    public float health;
    public float currenthealth;
    public float maxSpeed = 0f;
    public float acceleration = 0f;
    public float deceleration = 10f;
    public float brakeForce = 45f;
    public float rotationSpeed = 60f;
    public float slowDownRate = 2;
    //public GameObject nitroTrail;

    public bool nitroAutoRegen = true;

    private float currentSpeed = 0f;

    private float nitroSpeedMultiplier = 1.5f;
    private float nitroAccelerationMultiplayer = 2f;
    private float nitroFuelCapacity = 100;
    private float nitroFuelBurnout = 25f;
    private float nitroFuelRegenrate = 10f;
    public float currentNitrofuel;
    private float healthPercent;
    private bool isNitroActive = false;
    private bool isBoosting = false;
    private bool StatsSet;
    private bool offRoad;
    private GameObject spawnedModel;
    private bool hasAura = false;
    private bool hasNormalTyres = true;
    private bool hasOffRoadTyres = false;
    private bool hasAirTyres = false;

    private void Start()
    {
        if (StatsSet == false)
        {
            StatSetup();
            StatsSet = true;
        }
    }
    public void OnCollisionEnter(Collision collision)
    {   
        if(collision.gameObject.CompareTag("movable"))
        {
            collision.gameObject.GetComponent<NpcBehaviour>().collisionBehind(currentSpeed);
            float slowDown = 0.2f;
            float dmg = 5f;
            if(collision.gameObject.transform.position.z-transform.position.z<=3)
            {
                slowDown*=2f;
                dmg/=2;
            }
            else if(collision.gameObject.transform.position.z-transform.position.z<=4.5)
            {
                slowDown*=3/2;
                dmg/=2;
            }
            if(collision.gameObject.transform.position.z-transform.position.z>4.5&&hasAura)
            {
                slowDown*=2;
                dmg=1;
            }
            slowDown *= health/100;
            if(slowDown>0.9f) slowDown = 0.9f;
            currentSpeed*=slowDown;
            TakeDamage(dmg);
            
            /*if (hasAura)
            {
                currentSpeed *= 0.5f;
                
            }
            else
            {
                currentSpeed *= 0.2f;
            }*/
        }

        if (collision.gameObject.CompareTag("Damagetest"))
        {
            float dmg = 10;
            if(currentSpeed<10)dmg/=10;
            else if (currentSpeed<15)dmg/=2;
            currentSpeed= 1;
            TakeDamage(dmg);
        }
    }
    public void TakeDamage(float damageAmount) 
    {
        currenthealth -= damageAmount;
        currenthealth = Mathf.Clamp(currenthealth, 0f, Stattit.instance.health);
    }
    void FixedUpdate()
    {
        bool isPressingForward = Input.GetKey("w");
        bool isPressingBackward = Input.GetKey("s");
        bool ispressing = Input.GetKey("space") || Input.GetKey(KeyCode.LeftShift);

        float targetSpeed = 0f;
        float currentRate = deceleration;

        bool isMovingForward = currentSpeed > 0.05f;
        bool isMovingBackward = currentSpeed < -0.05f;

        
        healthPercent = currenthealth / health;
        float minAllowedspeed = maxSpeed/3;
        float healthAffectedMaxSpeed = Mathf.Lerp(minAllowedspeed, maxSpeed, healthPercent);

        
        if (isNitroActive && ispressing && isPressingForward && currentNitrofuel > 0) 
        {
            isBoosting = true;
            spawnedModel.GetComponent<PlayerUpgradeVisual>().OnOffNitro(true);
            currentNitrofuel -= nitroFuelBurnout * Time.fixedDeltaTime;
        }
        else 
        {
            isBoosting= false;
            spawnedModel.GetComponent<PlayerUpgradeVisual>().OnOffNitro(false);
            if (nitroAutoRegen&&currentNitrofuel < nitroFuelCapacity)
            {
                currentNitrofuel += nitroFuelRegenrate * Time.fixedDeltaTime;
            }
        }
        /*if (targetSpeed>healthAffectedMaxSpeed)
        {
            spawnedModel.GetComponent<PlayerUpgradeVisual>().nitro1.
        }*/
            

        if (isPressingForward)
        {
            if (isMovingBackward)
            {
                targetSpeed = 0f;
                currentRate = brakeForce;
            }
            if (isBoosting)
                {
                targetSpeed = healthAffectedMaxSpeed * nitroSpeedMultiplier;
                currentRate = acceleration * nitroAccelerationMultiplayer;
                }
            else
            {
                targetSpeed = healthAffectedMaxSpeed;
                currentRate = acceleration;
            }
        }
        else if (isPressingBackward)
        {
            if (isMovingForward)
            {
                targetSpeed = 0f;
                currentRate = brakeForce;
            }
            else
            {
                targetSpeed = -healthAffectedMaxSpeed/2;
                currentRate = acceleration;
            }
        }


        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, currentRate * Time.fixedDeltaTime);

        //transform.Translate(Vector3.forward * currentSpeed * Time.fixedDeltaTime);
        rb.linearVelocity = transform.forward * currentSpeed;
        //rb.MovePosition(transform.position + transform.forward * currentSpeed * Time.fixedDeltaTime);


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
    maxSpeed += maxSpeed * multiplier;
    }
    public void Acceleration(float multiplier) 
    {
    acceleration += acceleration * multiplier;
    }
    public void StatSetup()
    {
        maxSpeed = Stattit.instance.maxSpeed;
        acceleration = Stattit.instance.acceleration;
        brakeForce = Stattit.instance.brakeForce;
        health = Stattit.instance.health;
        currenthealth = health;
        currentNitrofuel = nitroFuelCapacity;
        hasAura = false;

        if (Stattit.instance.activeModelPrefab != null) 
        {
            if (spawnedModel != null) Destroy(spawnedModel);
            Transform spawnParent = modelSpawnPoint != null ? modelSpawnPoint : transform;
            spawnedModel = Instantiate(Stattit.instance.activeModelPrefab, spawnParent);
            spawnedModel.transform.localPosition = Vector3.zero + Stattit.instance.activeModelPositionOffset;
            spawnedModel.transform.localRotation = Quaternion.Euler(Stattit.instance.activeModelRotationOffset);
            

        }
    }
    public float GetCurrentSpeed()
    {
        return currentSpeed;
    }
    private IEnumerator SlowDownSequence()
    {
        //Debug.Log("Geting Slowed");
        while (offRoad)
        {
            if (!hasOffRoadTyres&&currentSpeed>maxSpeed/4)currentSpeed /= 1.2f;
            if (hasOffRoadTyres&&currentSpeed>maxSpeed/2)currentSpeed /= 1.1f;
            yield return new WaitForSeconds(0.1f);
        }
    }
    public void EnteredExitedOffroad(bool offroad)
    {
        offRoad=offroad;
        if(offroad)StartCoroutine(SlowDownSequence());
    }
    public void AddNitro()
    {
        isNitroActive = true;
    }
    public void AddSpikes()
    {
        spawnedModel.GetComponent<PlayerUpgradeVisual>().AddSpikes();
    }
    public void AddArmor()
    {
        spawnedModel.GetComponent<PlayerUpgradeVisual>().AddArmor();

        float armorHealthIncrease = 20f;
        Stattit.instance.health += armorHealthIncrease;
        currenthealth += armorHealthIncrease;
    }
    public void AddAura()
    {
        spawnedModel.GetComponent<PlayerUpgradeVisual>().AddAura();
        hasAura = true;
    }
    public void SwitchTires()
    {
        spawnedModel.GetComponent<PlayerUpgradeVisual>().SwitchTires();
       

    }
    public void AddNormalTyres()
    {
        hasOffRoadTyres = false;
        hasNormalTyres = true;
        hasAirTyres = false;
        SwitchTires();
    }
    public void AddOffroadTyres()
    {
        hasOffRoadTyres = true;
        hasNormalTyres = false;
        hasAirTyres = false;
        SwitchTires();
    }
    public void AddAirTyres()
    {
        hasOffRoadTyres = false;
        hasNormalTyres = false;
        hasAirTyres = true;
        SwitchTires();
    }
    public void GainNitro(float nitro)
    {
        currentNitrofuel+=nitro;
        if(currentNitrofuel > nitroFuelCapacity)currentNitrofuel = nitroFuelCapacity;
    }
    public float HealthPercentCheck()
    {
        return healthPercent;
    }
    public void Repair()
    {
        currenthealth = health;
    }
    public bool CheckAura()
    {
        return hasAura;
    }
}
