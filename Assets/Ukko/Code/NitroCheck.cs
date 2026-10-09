using UnityEngine;
using UnityEngine.UI;

public class NitroCheck : MonoBehaviour
{
    public Slider slider;
    public Player_movement player;
    // Update is called once per frame
    void Update()
    {
        slider.value = player.currentNitrofuel;
    }
}
