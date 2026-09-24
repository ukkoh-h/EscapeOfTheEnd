using UnityEngine;

public class Upgrade : MonoBehaviour
{
    public float speedMultiplier = 0.1f;
    public float accelerationMultiplier = 0.1f;
    public Player_movement player;

    public void SpeedUp()
    {
        player.Speed(speedMultiplier);
    }
    public void AccelerationUp()
    {
        player.Acceleration(accelerationMultiplier);
    }
}
