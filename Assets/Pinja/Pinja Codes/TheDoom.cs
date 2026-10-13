using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class TheDoom : MonoBehaviour
{

    // Doom wall variables
    public Rigidbody doomRb;
    public GameObject theDoom;
    public GameObject DoomStartingPosition;
    [SerializeField] AnimationCurve curve;
    [SerializeField] Transform player;
    public float currentTime;
    public float timeMultiplier = 0.5f;
    public float evaluatedTime; // Y axis of the plot / currentTime modified by our functions
	float curveMaxValue;
	float curveAlmostMaxValue;
	public float ExtrapolationDivisor = 50f; // Produces the distance from end of the curve to near-end point
	public float Acceleration = 0f; // Additional
	public float AccelerationStartTime = 1f; // Offset to exponential growth, use values below 1f to start acceleration during the curve evaluation
	Vector3 newPosition;
    /*public float doomPreEvaluatedPosition;
    public float doomEvaluatedPosition;
    public float doomTravelSpeed;
    public float doomMaxDistance;*/

    public UIManager UIManager;


    void Start()
    {
        doomRb = GetComponent<Rigidbody>();
        CalculateLinearRamp();
    }

    
    void Update()
    {
        // Makes The Doom move
        /*doomCurrentTime += Time.deltaTime;
        doomPreEvaluatedPosition = doomCurrentTime * doomTravelSpeed;
        doomEvaluatedPosition = doomCurve.Evaluate(doomPreEvaluatedPosition);
        Vector3 doomNewPosition = new Vector3(0f, 0f, doomEvaluatedPosition * doomMaxDistance);

        theDoom.transform.position = doomNewPosition;*/
        if (currentTime <= 1f) // We are within curve field on X axis, interpolate
		{
			evaluatedTime = curve.Evaluate(currentTime);
		}
		else // Outside curve field, extrapolate
		{
			LinearExtrapolate();
		}

		OptionalAcceleration();

		UpdateVisualization(); // Visualize the effect, or otherwise use currentTime and evaluatedTime to do whatever

		currentTime += Time.deltaTime * timeMultiplier;
    }

    // When The Doom Collides with player = Game Over!
    private void OnTriggerEnter(Collider collision)
    {
        //Doom checkaa nyt tagin sen sijaan, että tarkistaa nimens
        if (collision.gameObject.CompareTag("Player"))
        {
            PinjaLogicScript.LogicScript.GameOver();
            AudioManager.audioManager.PlaySFX("Game Over Explosion");
            Debug.Log("Game Over");
        }
        
    }
    private void LinearExtrapolate()
	{
		// Linear extrapolation, where the magic happens
		// Lerping would give us a value at a relative point between two values 
		// LerpUnclamped additionally lets us pick points outside of the 0 to 1 range

		evaluatedTime = Mathf.LerpUnclamped(
			curveAlmostMaxValue, // From almost-end
			curveMaxValue, // Towards end
			(currentTime - 1f) * ExtrapolationDivisor) + (curveMaxValue - curveAlmostMaxValue); // Point beyond the end, relative to almost-end

		// The math modifies the rate of change so it should perfectly align with the end of the curve
		// Without it we would be plotting the line relative to 0,0 coordinate
	}
    private void CalculateLinearRamp()
	{
		//Linear "ramp" for extrapolation
		curveMaxValue = curve.Evaluate(1f); // Sampling end of the curve
		curveAlmostMaxValue = curve.Evaluate(1f - 1f / ExtrapolationDivisor); // Sampling near-end of the curve, by subtracting 1 / divisor, so 100 gives us a point 1% off from the end
	}
    private void OptionalAcceleration()
	{
		// Time offset by AccelerationStartTime so it starts incrementing from 0f when currentTime reaches AccelerationStartTime
		// Math.Max takes larger of the two values so offsetTime cannot be below 0f
		float offsetTime = Math.Max(-(AccelerationStartTime - currentTime), 0f);
		float quadraticGrowth = (offsetTime * offsetTime) * Acceleration;
		// Multiply a value with itself for "quadratic" growth
		evaluatedTime += quadraticGrowth;
	}
    private void UpdateVisualization()
	{
		newPosition = new Vector3(0f, 0f, evaluatedTime);//(currentTime, evaluatedTime, 0f); // X represents time, Y the position of the wave along the track
		theDoom.transform.position = newPosition;
	}
    public void MoveDoom(float move)
    {
        currentTime += move*timeMultiplier;
        StoppedUpdate();
    }
    public bool CheckMove(float move)
    {
        float saveTime = currentTime;
        currentTime += move;
        StoppedUpdate();
        if (transform.position.z>= player.position.z-10)
        {
            currentTime = saveTime;
            return true;
        } 
        else
        {
            currentTime = saveTime;
            return false;
        }
    }
    public float GetSpendableTime()
    {
        float positionInTime = currentTime;
        float time = 0f;
        /*bool hundreds = true;
        bool tens = true;*/
        bool ones = true;
        bool added = false;

        /*while (hundreds)
        {
            if(player.position.z - transform.position.z > 10f)
            {
                currentTime += 100;
                time += 100;
                added = true;
                StoppedUpdate();
            } 
            else
            {
                if(added)
                {
                    currentTime -= 100;
                    time -= 100;
                }
                added = false;
                hundreds = false;
            }
        }
        Debug.Log(time + "," + tens);
        while (tens)
        {
            if(player.position.z - transform.position.z > 10f)
            {
                currentTime += 10;
                time += 10;
                added = true;
                StoppedUpdate();
            } 
            else
            {
                if(added)
                {
                    currentTime -= 10;
                    time -= 10;
                }
                added = false;
                tens = false;
            }
        }*/
        while (ones)
        {
            if(player.position.z - transform.position.z > 50f)
            {
                currentTime += 1*timeMultiplier;
                time += 1;
                added = true;
                StoppedUpdate();
            } 
            else
            {
                if(added)
                {
                    currentTime -= 1;
                    time -= 1;
                }
                added = false;
                ones = false;
            }
        }
        currentTime = positionInTime;
        return time;
    }
    private void StoppedUpdate()
    {
        if (currentTime <= 1f)
		{
			evaluatedTime = curve.Evaluate(currentTime);
		}
		else
		{
			LinearExtrapolate();
		}

		OptionalAcceleration();

		UpdateVisualization();

		currentTime += Time.deltaTime * timeMultiplier;
    }

}
