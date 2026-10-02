using UnityEngine;
[CreateAssetMenu(fileName = "NewVehicleData", menuName = "Vehicles/Vehicle Data")]
 
public class VehicleData : ScriptableObject
{
  public GameObject vehiclePrefab;
    public Vector3 modelRotationOffset;

    public string vehicleName;
    public float health;
    public float maxSpeed;
    public float acceleration;
    public float brakeForce;
}





