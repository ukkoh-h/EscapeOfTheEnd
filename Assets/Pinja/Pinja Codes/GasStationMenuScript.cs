using UnityEngine;

// MANAGES THE GAS STATION STORE MENU

public class GasStationMenuScript : MonoBehaviour
{
    public UIManager UIManager;
    public Upgrade Upgrades;
    public Prices storePrices;
    float lastEntranceTime;



    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.name == "PlayerStoreCollider" && Time.time - lastEntranceTime > 10)
        {
            PauseManager.PauseGame();
            UIManager.GasStationMenu.SetActive(true);
            UIManager.BullshitMenu.SetActive(true);
           // UIManager.HUD.SetActive(false);
            storePrices.priceToText();

            lastEntranceTime = Time.time;
            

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
