using UnityEngine;

public class Stattit : MonoBehaviour
{
    public static Stattit instance;


    public GameObject activeModelPrefab;
    public float health;
    public float maxSpeed;
    public float acceleration;
    public float brakeForce;
    public Vector3 activeModelPositionOffset;
    public Vector3 activeModelRotationOffset;
    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void LoadVehicleStats(VehicleData selectedVehicle)
    {
        if (selectedVehicle == null) return;
        
        
        health = selectedVehicle.health;
        maxSpeed = selectedVehicle.maxSpeed;
        acceleration = selectedVehicle.acceleration;
        brakeForce = selectedVehicle.brakeForce;
        activeModelPrefab = selectedVehicle.vehiclePrefab;
        activeModelRotationOffset = selectedVehicle.modelRotationOffset;
        activeModelPositionOffset = selectedVehicle.modelPositionOffset;
    }
}
