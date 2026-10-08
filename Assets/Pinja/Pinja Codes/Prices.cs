using UnityEngine;
using UnityEngine.UI;

public class Prices : MonoBehaviour
{

    public Player_movement player_movement;

    public float SpeedPriceMultp = 2f;
    public float AccelarationPriceMultp = 2f;

    // changing
    public float maxSpeedPrice;
    public float accelarationPrice;
    public float repairPrice;
    public float currentHealth;

    // always same
    public float tyrePrice = 500;
    public float bumperPrice = 500;
    public float spikesPrice = 500;
    public float armorPrice = 500;

    public Text RepairPriceText;
    public Text SpeedPriceText;
    public Text AccelarationPriceText;


    void Start()
    {
        maxSpeedPrice = 200f;
        accelarationPrice = 200f;
        
    }

    public void priceToText()
    {
        SpeedPriceText.text = maxSpeedPrice.ToString();
        AccelarationPriceText.text = accelarationPrice.ToString();
    }

    public void UpSpeedPrice()
    {
        maxSpeedPrice = maxSpeedPrice * SpeedPriceMultp;
    }

    public void UpAccelarationPrice()
    {
        accelarationPrice = accelarationPrice * AccelarationPriceMultp;
    }


    public void healthCheckForPrice()
    {
       currentHealth = player_movement.HealthPercentCheck();
    }

    public void setRepairPrice()
    {
        RepairPriceText.text = currentHealth.ToString();
    }
}
