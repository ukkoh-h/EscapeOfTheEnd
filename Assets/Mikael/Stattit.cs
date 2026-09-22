using JetBrains.Annotations;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Stattit : MonoBehaviour
{
    public static Stattit instance;        
    public float maxSpeed = 17f;
    public float acceleration = 25f;
    public float brakeForce = 45f;


    public void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

}
