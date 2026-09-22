using UnityEngine;

public class Upgrade : MonoBehaviour
{
    public float speedMultiplier = 0.2f;
    public float accelerationMultiplier = 0.2f;
    private Player_movement player;

    public void SpeedUp()
    {
        player.Speed(speedMultiplier);
    }
    public void AccelerationUp()
    {
        player.Acceleration(accelerationMultiplier);
    }
}
