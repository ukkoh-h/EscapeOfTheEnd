using UnityEngine;
using TMPro;
using UnityEngine.UI;

// MANAGES THE GAS STATION STORE MENU

public class GasStationMenuScript : MonoBehaviour
{

    public GameObject GasStationMenu;

    public Upgrade Upgrades;

    public GameObject TyreUpgrades1;
    public GameObject TyreUpgrades2;
    public GameObject TyreUpgrades3;

    bool UsingNormalTyres;
    bool UsingAirTyres;
    bool UsingOffRoadTyres;


    void Start()
    {
        GasStationMenu.SetActive(false);
        TyreUpgrades2.SetActive(false);
        TyreUpgrades3.SetActive(false);
        UsingNormalTyres = true;
    }


    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.name == "PlayerStoreCollider")
        {
            PauseManager.PauseGame();
            GasStationMenu.SetActive(true);

            if (UsingNormalTyres)
            {
                TyreUpgrades1.SetActive(true);
            }
            else if (UsingAirTyres)
            {
                TyreUpgrades2.SetActive(true);
            }
            else if (UsingOffRoadTyres)
            {
                TyreUpgrades3.SetActive(true);
            }
            

        }
        
    }

    // BUTTON
    public void OnClickLeaveStation()
    {
        PauseManager.ResumeGame();
        GasStationMenu.SetActive(false);
        TyreUpgrades1.SetActive(false);
        TyreUpgrades2.SetActive(false);
        TyreUpgrades3.SetActive(false);

    }

    // BUTTON
    public void OnClickRepairCar()
    {
        Debug.Log("Car Repaired");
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

    // BUTTON
    public void OnClickChangeToNormalTyres()
    {
        UsingNormalTyres = true;
        UsingAirTyres = false;
        UsingOffRoadTyres = false;
        Debug.Log("Changed To Normal Tyres");
    }

    // BUTTON
    public void OnClickChangeToAirTyres()
    {
        UsingNormalTyres = false;
        UsingAirTyres = true;
        UsingOffRoadTyres = false;
        Debug.Log("Changed To Air Tyres");

    }

    // BUTTON
    public void OnClickChangeToOffRoadTyres()
    {
        UsingNormalTyres = false;
        UsingAirTyres = false;
        UsingOffRoadTyres = true;
        Debug.Log("Changed To Off-Road Tyres");
    }


}
