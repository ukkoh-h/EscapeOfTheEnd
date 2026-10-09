using UnityEngine;
using UnityEngine.UI;

public class HealthCheck : MonoBehaviour
{
    public Slider slider;
    public Player_movement player;

    // Update is called once per frame
    void Update()
    {
        slider.value = player.HealthPercentCheck()*100;
    }
}
