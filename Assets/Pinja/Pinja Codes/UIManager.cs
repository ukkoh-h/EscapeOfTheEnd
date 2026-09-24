using TMPro;
using Unity.IntegerTime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// MANAGES UI MENUS AND CONNECTS TO BUTTONS

public class UIManager : MonoBehaviour
{
    public Upgrade Upgrades;

    // Menus
    public GameObject GameOverMenu;
    public GameObject GasStationMenu;

    // Doom HUD stuff
    public Slider _DoomDistanceSlider;
    public TMP_Text doomDistance;

    // Timer HUD
   // public Text PlayedTime;

    //Score HUD
    public Text DistanceDrivenText;
    public Text currentScore;
    public Text highScore;

    //Stats
    public Text MaxSpeed;
    public Text Accelaration;
    public Player_movement player;

    // Tyre Changing
    public GameObject TyreUpgrades1;
    public GameObject TyreUpgrades2;
    public GameObject TyreUpgrades3;
    public bool UsingNormalTyres;
    public bool UsingAirTyres;
    public bool UsingOffRoadTyres;

  //  public Button maxSpeed;
  //  public Button accelaration;
  //  public Button boost;
  //  public Button bumper;
  //  public Button spikes;



    void Start()
    {
        GameOverMenu.SetActive(false);
        GasStationMenu.SetActive(false);
        UsingNormalTyres = true;
    }

    
    void Update()
    {
        HUDupdates();
    }

    public void HUDupdates()
    {
        MaxSpeed.text = "Max Speed: " + player.maxSpeed.ToString(format: "F0");
        Accelaration.text = "Accelaration: " + player.acceleration.ToString(format: "F1");
        DistanceDrivenText.text = "Distance driven: " + PinjaLogicScript.LogicScript.distanceDriven.ToString(format: "F0");
        doomDistance.text = PinjaLogicScript.LogicScript.distance.ToString(format: "F0") + "m To Doom";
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
        currentScore.text = "Your Score: " + PinjaLogicScript.LogicScript.CurrentScore.ToString(format: "F1");
        highScore.text = "High Score: " + PinjaLogicScript.LogicScript.HighScore.ToString(format: "F1");
    }

    // BUTTON
    public void OnClickLeaveStation()
    {
        PauseManager.ResumeGame();
        GasStationMenu.SetActive(false);
        TyreUpgrades1.SetActive(false);
        TyreUpgrades2.SetActive(false);
        TyreUpgrades3.SetActive(false);

    }

    // BUTTON
    public void OnClickRepairCar()
    {
        Debug.Log("Car Repaired");
    }

    // BUTTON
    public void OnClickBuySpeedUpgrade()
    {
        Upgrades.SpeedUp();
    }

    // BUTTON
    public void OnClickBuyAccelarationUpgrade()
    {
        Upgrades.AccelerationUp();
    }

    // BUTTON
    public void OnClickChangeToNormalTyres()
    {
        UsingNormalTyres = true;
        UsingAirTyres = false;
        UsingOffRoadTyres = false;
        Debug.Log("Changed To Normal Tyres");
    }

    // BUTTON
    public void OnClickChangeToAirTyres()
    {
        UsingNormalTyres = false;
        UsingAirTyres = true;
        UsingOffRoadTyres = false;
        Debug.Log("Changed To Air Tyres");

    }

    // BUTTON
    public void OnClickChangeToOffRoadTyres()
    {
        UsingNormalTyres = false;
        UsingAirTyres = false;
        UsingOffRoadTyres = true;
        Debug.Log("Changed To Off-Road Tyres");
    }

    // BUTTON
    public void OnClickBuyBoost()
    {

    }

    // BUTTON
    public void OnClickBuyBumper()
    {

    }

    // BUTTON
    public void OnClickBuyTyreSpikes()
    {

    }

    // BUTTON
    public void OnClickBuyArmor()
    {

    }


}
