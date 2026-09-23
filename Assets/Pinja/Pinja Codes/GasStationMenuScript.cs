using UnityEngine;
using TMPro;
using UnityEngine.UI;

// MANAGES THE GAS STATION STORE MENU

public class GasStationMenuScript : MonoBehaviour
{

    public GameObject GasStationMenu;

    public Upgrade Upgrades;

   // public TMP_Text SpeedPrice;
   // public TMP_Text AccelarationCost;
    
    void Start()
    {
        GasStationMenu.SetActive(false);
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Huoltoasema")
        {
            GasStationMenu.SetActive(true);
            Time.timeScale = 0f;
            PinjaLogicScript.LogicScript.GameIsRunning = false;
            Debug.Log("Car Entered Station");

        }
        
    }

    // BUTTON
    public void OnClickLeaveStation()
    {
        GasStationMenu.SetActive(false);
        Time.timeScale = 1f;
        PinjaLogicScript.LogicScript.GameIsRunning = true;
       // AtGasStation = false;
    }

    // BUTTON
    public void OnClickRepairCar()
    {

    }

    // BUTTON
    public void OnClickBuySpeedUpgrade()
    {
        Upgrades.SpeedUp();
    }

    // BUTTON
    public void OnClickBuyAccelarationUpgrade()
    {
        Upgrades.AccelerationUp();
    }
}
