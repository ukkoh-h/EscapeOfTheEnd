using UnityEngine;

public class Upgrade : MonoBehaviour
{

    public Prices storePrices;

    public float speedMultiplier = 0.1f;
    public float accelerationMultiplier = 0.1f;
    public Player_movement player;

    public GameObject Aura;
    public GameObject Armor;
    public GameObject BetterTyres;
    public GameObject Spikes;

    public bool UsingNormalTyres;
    public bool UsingAirTyres;
    public bool UsingOffRoadTyres;

    void Start()
    {
        
    }
    public void SpeedUp()
    {
        player.Speed(speedMultiplier);
        storePrices.UpSpeedPrice();
    }
    public void AccelerationUp()
    {
        player.Acceleration(accelerationMultiplier);
        storePrices.UpAccelarationPrice();
    }

    public void AuraBumperUpgrade()
    {
        //Aura.SetActive(true);
        player.AddAura();
    }

    public void ArmorUpgrade()
    {
        //Armor.SetActive(true);
        player.AddArmor();
    }

    public void NormalTyresUpgrade()
    {   player.AddNormalTyres();
        //BetterTyres.SetActive(false);
        UsingNormalTyres = true;
        UsingAirTyres = false;
        UsingOffRoadTyres = false;
    }

    public void AirTyresUpgrade()
    {   player.AddAirTyres();
        //BetterTyres.SetActive(true);
        UsingNormalTyres = false;
        UsingAirTyres = true;
        UsingOffRoadTyres = false;
    }

    public void OffRoadTyresUpgrade()
    {   player.AddOffroadTyres();
        //BetterTyres.SetActive(true);
        UsingNormalTyres = false;
        UsingAirTyres = false;
        UsingOffRoadTyres = true;
    }


    public void SpikesUpgrade()
    {
        player.AddSpikes();
    }
}
