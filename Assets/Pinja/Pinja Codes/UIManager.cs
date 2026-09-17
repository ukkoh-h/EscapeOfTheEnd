using UnityEngine;
using UnityEngine.UI;
using Unity.VisualScripting;
using TMPro;
using UnityEngine.SceneManagement;

// MANAGES UI MENUS AND CONNECTS TO BUTTONS

public class UIManager : MonoBehaviour
{
    // Menus
    public GameObject GameOverMenu;
    public GameObject GasStationMenu;

    // Doom HUD stuff
    public Slider _DoomDistanceSlider;
    public TMP_Text doomDistance;
    public GameObject TheDoom;
    public GameObject player;

    void Start()
    {
        GameOverMenu.SetActive(false);
        GasStationMenu.SetActive(false);
    }

    
    void Update()
    {
        CalculateDoomDistance();
    }

    // The end menu appears -> LogicScript
    public void GameOver()
    {
        GameOverMenu.SetActive(true);
    }

    // BUTTON
    public void OnClickRestartGame()
    {
        LogicScript.Instance.RestartGame();
    }

    // BUTTON
    public void OnClickQuitGame()
    {
        LogicScript.Instance.QuitGame();
    }

    public void CalculateDoomDistance()
    {
        // calculates doom distance to player and displays it
        float distance = Vector3.Distance(TheDoom.transform.position, player.transform.position);
        doomDistance.text = distance.ToString(format: "F1");
        _DoomDistanceSlider.value = distance;
        
    }

}
