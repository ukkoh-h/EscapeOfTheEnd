using JetBrains.Annotations;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Stattit : MonoBehaviour
{
    public static Stattit instance;        
   

    public float health;
    public float maxSpeed;
    public float acceleration;
    public float brakeForce;


    public void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }
    public void LoadVehicleStats(VehicleData selectedVehicle)
    {
        health = selectedVehicle.health;
        maxSpeed = selectedVehicle.maxSpeed;
        acceleration = selectedVehicle.acceleration;
        brakeForce = selectedVehicle.brakeForce;
        
        
    }
    }
