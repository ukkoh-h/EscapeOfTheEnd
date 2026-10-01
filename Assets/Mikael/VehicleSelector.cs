using UnityEngine;

public class VechileSelector : MonoBehaviour
{
    public VehicleData chosenVehicle; 

    void Start()
    {
        if (Stattit.instance != null && chosenVehicle != null)
        {
            
            Stattit.instance.LoadVehicleStats(chosenVehicle);
        }
    }
}
