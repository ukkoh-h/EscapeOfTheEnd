using UnityEngine;
using TMPro;
using UnityEngine.UI;

// MANAGES THE GAS STATION STORE MENU

public class GasStationMenuScript : MonoBehaviour
{

    public GameObject GasStationMenu;

    public Upgrade Upgrades;

   // public Text SpeedPrice;
   // public Text AccelarationCost;
    
    void Start()
    {
        GasStationMenu.SetActive(false);
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Huoltoasema")
        {
            GasStationMenu.SetActive(true);
            PauseManager.PauseGame();
            Debug.Log("Car Entered Station");

        }
        
    }

    // BUTTON
    public void OnClickLeaveStation()
    {
        GasStationMenu.SetActive(false);
        PauseManager.ResumeGame();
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
