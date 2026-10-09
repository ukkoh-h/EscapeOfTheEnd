using UnityEngine;

// MANAGES THE GAS STATION STORE MENU

public class GasStationMenuScript : MonoBehaviour
{
    public UIManager UIManager;
    public Upgrade Upgrades;
    public Prices storePrices;



    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.name == "PlayerStoreCollider")
        {
            PauseManager.PauseGame();
            UIManager.GasStationMenu.SetActive(true);
           // UIManager.HUD.SetActive(false);
            storePrices.priceToText();
            

            if (Upgrades.UsingNormalTyres)
            {
                UIManager.TyreUpgrades1.SetActive(true);
                UIManager.airTyres1Button.interactable = true;
                UIManager.offRoadTyres1Button.interactable = true;
            }
            else if (Upgrades.UsingAirTyres)
            {
                UIManager.TyreUpgrades2.SetActive(true);
                UIManager.normalTyres1Button.interactable = true;
                UIManager.offRoadTyres2Button.interactable = true;
            }
            else if (Upgrades.UsingOffRoadTyres)
            {
                UIManager.TyreUpgrades3.SetActive(true);
                UIManager.airTyres2Button.interactable = true;
                UIManager.normalTyres2Button.interactable = true;
            }
        }
        
    }


    


}
