using TMPro;
using Unity.IntegerTime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// MANAGES UI MENUS AND CONNECTS TO BUTTONS

public class UIManager : MonoBehaviour
{
    // Menus
    public GameObject GameOverMenu;

    // Doom HUD stuff
    public Slider _DoomDistanceSlider;
    public TMP_Text doomDistance;

    // Timer HUD
   // public Text PlayedTime;

    //Score HUD
    public Text DistanceDrivenText;
    public Text currentScore;
    public Text highScore;



    void Start()
    {
        GameOverMenu.SetActive(false);
    }

    
    void Update()
    {
        HUDupdates();
    }

    public void HUDupdates()
    {
       // currentScore.text = "Current Score: " + PinjaLogicScript.LogicScript.CurrentScore.ToString(format: "F1");
       // highScore.text = "High Score: " + PinjaLogicScript.LogicScript.HighScore.ToString(format: "F1");
       // PlayedTime.text = "Time: " + PinjaLogicScript.LogicScript.TimeT.ToString(format: "F1");
        DistanceDrivenText.text = "Distance driven: " + PinjaLogicScript.LogicScript.distanceDriven.ToString(format: "F0");
        doomDistance.text = PinjaLogicScript.LogicScript.distance.ToString(format: "F0");
        _DoomDistanceSlider.value = PinjaLogicScript.LogicScript.distance;
    }

    // BUTTON
    public void OnClickRestartGame()
    {
        PinjaLogicScript.LogicScript.RestartGame();
    }

    // BUTTON
    public void OnClickQuitGame()
    {
        PinjaLogicScript.LogicScript.QuitGame();
    }

    //makes end menu appear -> LogicScript
    public void gameOver()
    {
        GameOverMenu.SetActive(true);
        currentScore.text = "Current Score: " + PinjaLogicScript.LogicScript.CurrentScore.ToString(format: "F1");
        highScore.text = "High Score: " + PinjaLogicScript.LogicScript.HighScore.ToString(format: "F1");
    }
    
}
