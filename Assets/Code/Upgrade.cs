using UnityEngine;

public class Upgrade : MonoBehaviour
{

    public Prices storePrices;

    public float speedMultiplier = 0.1f;
    public float accelerationMultiplier = 0.1f;
    public Player_movement player;

    public bool UsingNormalTyres;
    public bool UsingAirTyres;
    public bool UsingOffRoadTyres;

    void Start()
    {
        
    }

    void Update()
    {
        CheckIfExists();
    }

    void CheckIfExists()
    {
        if (!player && GameObject.FindGameObjectWithTag("Player"))
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player_movement>();
        }

        if (!storePrices && GameObject.FindGameObjectWithTag("Prices"))
        {
            storePrices = GameObject.FindGameObjectWithTag("Prices").GetComponent<Prices>();
        }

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
        player.AddAura();
    }

    public void ArmorUpgrade()
    {
        player.AddArmor();
    }

    public void NormalTyresUpgrade()
    {   
        player.AddNormalTyres();
        UsingNormalTyres = true;
        UsingAirTyres = false;
        UsingOffRoadTyres = false;
    }

    public void AirTyresUpgrade()
    {   
        player.AddAirTyres();
        UsingNormalTyres = false;
        UsingAirTyres = true;
        UsingOffRoadTyres = false;
    }

    public void OffRoadTyresUpgrade()
    {   
        player.AddOffroadTyres();
        UsingNormalTyres = false;
        UsingAirTyres = false;
        UsingOffRoadTyres = true;
    }


    public void SpikesUpgrade()
    {
        player.AddSpikes();
    }
    public void NitroUpgrade() 
    {
        player.AddNitro();
    }
}
