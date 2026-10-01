using UnityEngine;
[CreateAssetMenu(fileName = "NewVehicleData", menuName = "Vehicles/Vehicle Data")]
public class VehicleData : ScriptableObject
{
    public string vehicleName;
    public float health;
    public float maxSpeed;
    public float acceleration;
    public float brakeForce;
}





