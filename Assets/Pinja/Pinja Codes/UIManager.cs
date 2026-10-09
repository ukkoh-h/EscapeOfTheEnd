using Unity.IntegerTime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// MANAGES UI MENUS AND CONNECTS TO BUTTONS

public class UIManager : MonoBehaviour
{
    public Upgrade Upgrades;
    public Prices storePrices;
    public Player_movement playerMovement;
    

    // Menus
    public GameObject GameOverMenu;
    public GameObject GasStationMenu;
    public GameObject PauseMenu;
    public GameObject SettingsMenu;
    public GameObject HUD;

    // Doom HUD stuff
    public Slider _DoomDistanceSlider;
    public Text doomDistance;
    public Slider _HealthBar;
    public Slider _BoostBar;
    public GameObject BoostBar;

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

    public GameObject blackBar1;
    public GameObject blackBar2;
    public GameObject blackBar3;
    public GameObject blackBar4;

    // Buttons
    public Button repairButton;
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
        BoostBar.SetActive(false);
        

    }

    
    void Update()
    {
        HUDupdates();

            if (Input.GetKey(KeyCode.P))
            {
                PauseMenu.SetActive(true);
                PauseManager.PauseGame();

            }

        storePrices.healthCheckForRepairPrice();
    }

    public void HUDupdates()
    {
        MaxSpeed.text = "Max Speed: " + player.maxSpeed.ToString(format: "F0");
        Accelaration.text = "Accelaration: " + player.acceleration.ToString(format: "F0");
        DistanceDrivenText.text = "Distance driven: " + PinjaLogicScript.LogicScript.distanceDriven.ToString(format: "F0");
        _DoomDistanceSlider.value = PinjaLogicScript.LogicScript.distance;

        doomDistance.text = "Distance To The End: " + PinjaLogicScript.LogicScript.distance.ToString(format: "F0");
    
    }

    // BUTTON
    public void OnClickRestartGame()
    {
        AudioManager.audioManager.PlaySFX("Button");
        PinjaLogicScript.LogicScript.RestartGame();
    }

    // BUTTON
    public void OnClickQuitGame()
    {
        AudioManager.audioManager.PlaySFX("Button");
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
        AudioManager.audioManager.PlaySFX("Button");
        PauseManager.ResumeGame();
        GasStationMenu.SetActive(false);
       // HUD.SetActive(true);
        TyreUpgrades1.SetActive(false);
        TyreUpgrades2.SetActive(false);
        TyreUpgrades3.SetActive(false);

    }

    // BUTTON
    public void OnClickRepairCar()
    {
        AudioManager.audioManager.PlaySFX("Button");
        Debug.Log("Car Repaired");
        playerMovement.Repair();

    }

    // BUTTON
    public void OnClickBuySpeedUpgrade()
    {
        AudioManager.audioManager.PlaySFX("Button");
        Upgrades.SpeedUp();
        storePrices.UpSpeedPrice();
        storePrices.priceToText();
    }

    // BUTTON
    public void OnClickBuyAccelarationUpgrade()
    {
        AudioManager.audioManager.PlaySFX("Button");
        Upgrades.AccelerationUp();
        storePrices.UpAccelarationPrice();
        storePrices.priceToText();
    }

    // BUTTON
    public void OnClickChangeToNormalTyres()
    {
        AudioManager.audioManager.PlaySFX("Button");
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
        AudioManager.audioManager.PlaySFX("Button");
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
        AudioManager.audioManager.PlaySFX("Button");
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
        AudioManager.audioManager.PlaySFX("Button");
        boostButton.interactable = false;
        blackBar1.SetActive(true);
        Upgrades.NitroUpgrade();
        BoostBar.SetActive(true);
    }

    // BUTTON
    public void OnClickBuyBumper()
    {
        AudioManager.audioManager.PlaySFX("Button");
        Upgrades.AuraBumperUpgrade();
        bumperButton.interactable = false;
        blackBar2.SetActive(true);
    }

    // BUTTON
    public void OnClickBuyTyreSpikes()
    {
        AudioManager.audioManager.PlaySFX("Button");
        Upgrades.SpikesUpgrade();
        spikesButton.interactable = false;
        blackBar3.SetActive(true);
    }

    // BUTTON
    public void OnClickBuyArmor()
    {
        AudioManager.audioManager.PlaySFX("Button");
        Upgrades.ArmorUpgrade();
        armorButton.interactable = false;
        blackBar4.SetActive(true);
    }


    public void OnClickResumeGame()
    {
        AudioManager.audioManager.PlaySFX("Button");
        PauseManager.ResumeGame();
        PauseMenu.SetActive(false);
        
    }

    // BUTTON
    public void OnClickOpenSettingsMenu()
    {
        AudioManager.audioManager.PlaySFX("Button");
        SettingsMenu.SetActive(true);
        PauseMenu.SetActive(false);

        _musicSlider.value = AudioManager.audioManager.musicSource.volume;
        _sfxSlider.value = AudioManager.audioManager.sfxSource.volume;

        if (AudioManager.audioManager.musicSource.mute)
        {
            musicButton.image.sprite = musicMuteSprite;
        }
        else
        {
            musicButton.image.sprite = musicSprite;
        }

        if (AudioManager.audioManager.sfxSource.mute)
        {
            sfxButton.image.sprite = sfxMuteSprite;
        }
        else
        {
            sfxButton.image.sprite = sfxSprite;
        }
    }

    // Music Slider Value
    public void MusicVolumeSlider()
    {
        AudioManager.audioManager.MusicVolume(_musicSlider.value);

    }

    // Sound Slider Value
    public void SFXVolumeSlider()
    {
        AudioManager.audioManager.SFXVolume(_sfxSlider.value);
    }

    //BUTTON
    public void ToggleMusic()
    {
        AudioManager.audioManager.ToggleMusic();
        AudioManager.audioManager.PlaySFX("Button");

        if (AudioManager.audioManager.musicSource.mute)
        {
            musicButton.image.sprite = musicMuteSprite;
        }
        else
        {
            musicButton.image.sprite = musicSprite;
        }
    }

    //BUTTON
    public void ToggleSFX()
    {
        AudioManager.audioManager.ToggleSFX();
        AudioManager.audioManager.PlaySFX("Button");

        if (AudioManager.audioManager.sfxSource.mute)
        {
            sfxButton.image.sprite = sfxMuteSprite;
        }
        else
        {
            sfxButton.image.sprite = sfxSprite;
        }
    }

    // BUTTON
    public void OnClickCloseSettingsMenu()
    {
        AudioManager.audioManager.PlaySFX("Button");
        SettingsMenu.SetActive(false);
        PauseMenu.SetActive(true);
    }

    // BUTTON
    public void OnClickBackToMainMenu()
    {
        AudioManager.audioManager.PlaySFX("Button");
        SceneManager.LoadScene("MainMenu");
    }

}
