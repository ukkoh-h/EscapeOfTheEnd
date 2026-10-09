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
                UIManager.offRoadTyresButton.interactable = true;
            }
   
            else if (Upgrades.UsingOffRoadTyres)
            {
                UIManager.TyreUpgrades2.SetActive(true);
                UIManager.normalTyresButton.interactable = true;
            }
        }
        
    }


    


}
