using UnityEngine;

// MANAGES THE GAS STATION STORE MENU

public class GasStationMenuScript : MonoBehaviour
{
    public UIManager UIManager;
    public Upgrade Upgrades;
    

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.name == "PlayerStoreCollider")
        {
            PauseManager.PauseGame();
            UIManager.GasStationMenu.SetActive(true);

            if (Upgrades.UsingNormalTyres)
            {
                UIManager.TyreUpgrades1.SetActive(true);
            }
            else if (Upgrades.UsingAirTyres)
            {
                UIManager.TyreUpgrades2.SetActive(true);
            }
            else if (Upgrades.UsingOffRoadTyres)
            {
                UIManager.TyreUpgrades3.SetActive(true);
            }

          /*  if (PlayerPrefs.GetInt("buttonState") == 1)
            {
                UIManager.boostButton.interactable = false;
            }
            else
            {
                PlayerPrefs.SetInt("buttonState", 0);
            }
          */
            

        }
        
    }

    


}
