using System;
using UnityEngine;

public class CurveExtrapolation : MonoBehaviour
{
	[SerializeField] AnimationCurve curve;
	[SerializeField] Transform visualizationTransform;
	public float currentTime; // Clock of the visualization, or X axis of the plot
	public float timeMultiplier = 0.5f; // Speed of time incrementing / speed of the motion
	public float evaluatedTime; // Y axis of the plot / currentTime modified by our functions
	float curveMaxValue;
	float curveAlmostMaxValue;
	public float ExtrapolationDivisor = 50f; // Produces the distance from end of the curve to near-end point
	public float Acceleration = 0f; // Additional
	public float AccelerationStartTime = 1f; // Offset to exponential growth, use values below 1f to start acceleration during the curve evaluation
	Vector3 newPosition;

	void Start()
	{
		CalculateLinearRamp(); //Picks a point at the end of the curve and another right before the end so we can plot the line using the two

		// Debug.Log($"Curve max and almost max values are: {curveMaxValue} and {curveAlmostMaxValue} with a difference of {curveMaxValue - curveAlmostMaxValue}");

	}

	void Update()
	{
		CalculateLinearRamp(); // Do this in only in Start or Awake if the curve doesn't need to change during game, again here so curve can be edited for easy testing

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

	void LinearExtrapolate()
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

	void CalculateLinearRamp()
	{
		//Linear "ramp" for extrapolation
		curveMaxValue = curve.Evaluate(1f); // Sampling end of the curve
		curveAlmostMaxValue = curve.Evaluate(1f - 1f / ExtrapolationDivisor); // Sampling near-end of the curve, by subtracting 1 / divisor, so 100 gives us a point 1% off from the end
	}

	void OptionalAcceleration()
	{
		// Time offset by AccelerationStartTime so it starts incrementing from 0f when currentTime reaches AccelerationStartTime
		// Math.Max takes larger of the two values so offsetTime cannot be below 0f
		float offsetTime = Math.Max(-(AccelerationStartTime - currentTime), 0f);
		float quadraticGrowth = (offsetTime * offsetTime) * Acceleration;
		// Multiply a value with itself for "quadratic" growth
		evaluatedTime += quadraticGrowth;
	}

	void UpdateVisualization()
	{
		// Move transform to visualize the curve, but only within the board
		if (currentTime < 2f && evaluatedTime < 2f)
		{
			newPosition = new Vector3(currentTime, evaluatedTime, 0f); // X represents time, Y the position of the wave along the track
			visualizationTransform.localPosition = newPosition;
		}
		else
		{
			currentTime = 0f; // Reset time to loop visualization
		}
	}
}
