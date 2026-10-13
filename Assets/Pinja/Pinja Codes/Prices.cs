using UnityEngine;
using UnityEngine.UI;

public class Prices : MonoBehaviour
{

    public Player_movement player_movement;

    public float SpeedPriceMultp = 1.2f;
    public float AccelarationPriceMultp = 1.2f;
    public float ArmorPriceMult = 1.2f;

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
    public Text ArmorPriceText;


    void Start()
    {

        maxSpeedPrice = 200f;
        accelarationPrice = 200f;
        armorPrice = 200f;

    }
    void Update()
    {
        CheckIfExists();
    }

    void CheckIfExists()
    {
        if (!player_movement && GameObject.FindGameObjectWithTag("Player"))
        {
            player_movement = GameObject.FindGameObjectWithTag("Player").GetComponent<Player_movement>();
        }

        if (!RepairPriceText && GameObject.FindGameObjectWithTag("RepairPriceText"))
        {
            
           RepairPriceText = GameObject.FindGameObjectWithTag("RepairPriceText").GetComponent<Text>();
        }

        if (!SpeedPriceText && GameObject.FindGameObjectWithTag("SpeedPriceText"))
        {
            SpeedPriceText = GameObject.FindGameObjectWithTag("SpeedPriceText").GetComponent<Text>();
        }

        if (!AccelarationPriceText && GameObject.FindGameObjectWithTag("AccelarationPriceText"))
        {
            AccelarationPriceText = GameObject.FindGameObjectWithTag("AccelarationPriceText").GetComponent<Text>();
        }

        if (!ArmorPriceText && GameObject.FindGameObjectWithTag("ArmorPriceText"))
        {
            ArmorPriceText = GameObject.FindGameObjectWithTag("ArmorPriceText").GetComponent<Text>();
        }

    }

    public void priceToText()
    {
        SpeedPriceText.text = maxSpeedPrice.ToString(format: "F0");
        AccelarationPriceText.text = accelarationPrice.ToString(format: "F0");
        ArmorPriceText.text = armorPrice.ToString(format: "F0");
        RepairPriceText.text = repairPrice.ToString(format:"F0");

    }

    public void UpSpeedPrice()
    {
        maxSpeedPrice = maxSpeedPrice * SpeedPriceMultp;
    }

    public void UpAccelarationPrice()
    {
        accelarationPrice = accelarationPrice * AccelarationPriceMultp;
    }

    public void UpArmorPrice()
    {
        armorPrice = armorPrice * ArmorPriceMult;
    }


    public void healthCheckForRepairPrice()
    {
       currentHealth = player_movement.HealthPercentCheck();
        repairPrice = 100 - currentHealth * 10;
    }

}
