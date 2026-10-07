using UnityEngine;
[CreateAssetMenu(fileName = "NewVehicleData", menuName = "Vehicles/Vehicle Data")]
 
public class VehicleData : ScriptableObject
{
  public GameObject vehiclePrefab;
    public Vector3 modelRotationOffset;
    public Vector3 modelPositionOffset;

    public string vehicleName;
    public float health;
    public float maxSpeed;
    public float acceleration;
    public float brakeForce;
}





