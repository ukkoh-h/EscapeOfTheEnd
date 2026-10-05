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
    public Text doomDistance;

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

    // Buttons
    public Button boostButton;
    public Button bumperButton;
    public Button spikesButton;
    public Button armorButton;
    public Button normalTyres1Button;
    public Button normalTyres2Button;
    public Button airTyres1Button;
    public Button airTyres2Button;
    public Button offRoadTyres1Button;
    public Button offRoadTyres2Button;

    // Settings Menu
    public Slider _musicSlider, _sfxSlider;
    public GameObject settingsMenu;
    public Button musicButton;
    public Button sfxButton;
    public Sprite musicSprite;
    public Sprite musicMuteSprite;
    public Sprite sfxSprite;
    public Sprite sfxMuteSprite;

    // Price
    public Text SpeedPriceText;
    public Text AccelarationPriceText;


    void Start()
    {
        GameOverMenu.SetActive(false);
        GasStationMenu.SetActive(false);
        Upgrades.UsingNormalTyres = true;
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
        doomDistance.text = "Time Left: " + PinjaLogicScript.LogicScript.TimeD.ToString(format: "F0");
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
       // SpeedPriceText.text = 
    }

    // BUTTON
    public void OnClickBuyAccelarationUpgrade()
    {
        Upgrades.AccelerationUp();
       // AccelarationPriceText.text =
    }

    // BUTTON
    public void OnClickChangeToNormalTyres()
    {
        Upgrades.NormalTyresUpgrade();
        Debug.Log("Changed To Normal Tyres");
        normalTyres1Button.interactable = false;
        normalTyres2Button.interactable = false;
        airTyres1Button.interactable = false;
        airTyres2Button.interactable = false;
        offRoadTyres1Button.interactable = false;
        offRoadTyres2Button.interactable = false;
    }

    // BUTTON
    public void OnClickChangeToAirTyres()
    {
        Upgrades.AirTyresUpgrade();
        Debug.Log("Changed To Air Tyres");
        normalTyres1Button.interactable = false;
        normalTyres2Button.interactable = false;
        airTyres1Button.interactable = false;
        airTyres2Button.interactable = false;
        offRoadTyres1Button.interactable = false;
        offRoadTyres2Button.interactable = false;

    }

    // BUTTON
    public void OnClickChangeToOffRoadTyres()
    {
        Upgrades.OffRoadTyresUpgrade();
        Debug.Log("Changed To Off-Road Tyres");
        normalTyres1Button.interactable = false;
        normalTyres2Button.interactable = false;
        airTyres1Button.interactable = false;
        airTyres2Button.interactable = false;
        offRoadTyres1Button.interactable = false;
        offRoadTyres2Button.interactable = false;
    }

    // BUTTON
    public void OnClickBuyBoost()
    {
        boostButton.interactable = false;
       // PlayerPrefs.SetInt("buttonState", 1);
    }

    // BUTTON
    public void OnClickBuyBumper()
    {
        Upgrades.AuraBumperUpgrade();
        bumperButton.interactable = false;
    }

    // BUTTON
    public void OnClickBuyTyreSpikes()
    {
        Upgrades.SpikesUpgrade();
        spikesButton.interactable = false;
    }

    // BUTTON
    public void OnClickBuyArmor()
    {
        Upgrades.ArmorUpgrade();
        armorButton.interactable = false;
    }


}
