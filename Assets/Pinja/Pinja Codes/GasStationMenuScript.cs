using UnityEngine;

// MANAGES THE GAS STATION STORE MENU

public class GasStationMenuScript : MonoBehaviour
{
    public UIManager UIManager;
    

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.name == "PlayerStoreCollider")
        {
            PauseManager.PauseGame();
            UIManager.GasStationMenu.SetActive(true);

            if (UIManager.UsingNormalTyres)
            {
                UIManager.TyreUpgrades1.SetActive(true);
            }
            else if (UIManager.UsingAirTyres)
            {
                UIManager.TyreUpgrades2.SetActive(true);
            }
            else if (UIManager.UsingOffRoadTyres)
            {
                UIManager.TyreUpgrades3.SetActive(true);
            }
            

        }
        
    }

    


}
