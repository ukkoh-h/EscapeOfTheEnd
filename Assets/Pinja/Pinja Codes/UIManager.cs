using Unity.IntegerTime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// MANAGES UI MENUS AND CONNECTS TO BUTTONS

public class UIManager : MonoBehaviour
{
    public TheDoom Doom;
    public Upgrade Upgrades;
    public Prices storePrices;
    public Player_movement playerMovement;
    

    // Menus
    public GameObject GameOverMenu;
    public GameObject GasStationMenu;
    public GameObject PauseMenu;
    public GameObject SettingsMenu;
    public GameObject HUD;
    public GameObject TutorialMenu;

    // Doom HUD stuff
    public Slider _DoomDistanceSlider;
    public Text doomDistance;
    public Slider _HealthBar;
    public Slider _BoostBar;
    public GameObject BoostBar;

    // Timer HUD
   // public Text PlayedTime;

    //Score HUD
   // public Text DistanceDrivenText;
    public Text currentScore;
    public Text highScore;

    //Stats
    public Text MaxSpeed;
    public Text Accelaration;
    public Text ArmorAmount;
    public Player_movement player;

    // Tyre Changing
    public GameObject TyreUpgrades1;
    public GameObject TyreUpgrades2;

    public GameObject blackBar1;
    public GameObject blackBar2;
    public GameObject blackBar3;
    public GameObject tyreBar;
    public GameObject tyreBar2;


    // Buttons
    public Button repairButton;
    public Button boostButton;
    public Button bumperButton;
    public Button spikesButton;
    public Button normalTyresButton;
    public Button offRoadTyresButton;

    // Settings Menu
    public Slider _musicSlider, _sfxSlider;
    public Button musicButton;
    public Button sfxButton;
    public Sprite musicSprite;
    public Sprite musicMuteSprite;
    public Sprite sfxSprite;
    public Sprite sfxMuteSprite;

    // INFORMATION
    public GameObject SpeedInfo;
    public GameObject AccelarationInfo;
    public GameObject ArmorInfo;
    public GameObject BoostInfo;
    public GameObject BumperInfo;
    public GameObject SpikesInfo;
    public GameObject TyresInfo;


    void Start()
    {
        GameOverMenu.SetActive(false);
        GasStationMenu.SetActive(false);
        Upgrades.UsingNormalTyres = true;
        BoostBar.SetActive(false);
        TutorialMenu.SetActive(false);
        HUD.SetActive(true);


    }

    
    void Update()
    {
        HUDupdates();

            if (Input.GetKey(KeyCode.P) || Input.GetKey(KeyCode.Escape))
            {
                PauseMenu.SetActive(true);
                PauseManager.PauseGame();

            }

        storePrices.healthCheckForRepairPrice();
        checkIfExists();
    }

    public void HUDupdates()
    {
        MaxSpeed.text = "Max Speed = " + player.maxSpeed.ToString(format: "F0");
        Accelaration.text = "Accelaration = " + player.acceleration.ToString(format: "F0");
        ArmorAmount.text = "Armor = " + player.health.ToString(format: "F0");

        _DoomDistanceSlider.value = PinjaLogicScript.LogicScript.distance;

    }

    public void DoomCurrencyCheck()
    {
        storePrices.UsableTimeCheck(Doom.GetSpendableTime());
        doomDistance.text = " " + storePrices.usableTime.ToString(format: "F0");
    }

    public void checkIfExists()
    {
        if (!Upgrades && GameObject.FindGameObjectWithTag("Upgrades"))
        {
            Upgrades = GameObject.FindGameObjectWithTag("Upgrades").GetComponent<Upgrade>();
        }
        if (!storePrices && GameObject.FindGameObjectWithTag("Prices"))
        {
            storePrices = GameObject.FindGameObjectWithTag("Prices").GetComponent<Prices>();
        }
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
        TyreUpgrades1.SetActive(false);
        TyreUpgrades2.SetActive(false);
        tyreBar.SetActive(false);
        tyreBar2.SetActive(false);
        SpeedInfo.SetActive(false);
        AccelarationInfo.SetActive(false);
        ArmorInfo.SetActive(false);
        BoostInfo.SetActive(false);
        BumperInfo.SetActive(false);
        SpikesInfo.SetActive(false);
        TyresInfo.SetActive(false);

    }

    // BUTTON
    public void OnClickRepairCar()
    {
       // AudioManager.audioManager.PlaySFX("Button");
        AudioManager.audioManager.PlaySFX("Repair");
        Debug.Log("Car Repaired");
        if(storePrices.canBuy(storePrices.repairPrice))playerMovement.Repair();
        repairButton.interactable = false;
        DoomCurrencyCheck();
    }

    // BUTTON
    public void OnClickBuySpeedUpgrade()
    {
        AudioManager.audioManager.PlaySFX("Button");
        if(storePrices.canBuy(storePrices.maxSpeedPrice))
        {
            Upgrades.SpeedUp();
            storePrices.UpSpeedPrice();
            storePrices.priceToText();
            Doom.MoveDoom(storePrices.maxSpeedPrice);
            DoomCurrencyCheck();
        }
    }

    // BUTTON
    public void OnClickBuyAccelarationUpgrade()
    {
        AudioManager.audioManager.PlaySFX("Button");
        if(storePrices.canBuy(storePrices.accelarationPrice))
        {
            Upgrades.AccelerationUp();
            storePrices.UpAccelarationPrice();
            storePrices.priceToText();
            Doom.MoveDoom(storePrices.accelarationPrice);
            DoomCurrencyCheck();
        }
    }

    // BUTTON
    public void OnClickBuyArmor()
    {
        AudioManager.audioManager.PlaySFX("Button");
        if(storePrices.canBuy(storePrices.armorPrice))
        {
            Upgrades.ArmorUpgrade();
            storePrices.UpArmorPrice();
            storePrices.priceToText();
            Doom.MoveDoom(storePrices.armorPrice);
            DoomCurrencyCheck();
        }
    }

    // BUTTON
    public void OnClickChangeToNormalTyres()
    {
        AudioManager.audioManager.PlaySFX("Button");
        if(storePrices.canBuy(storePrices.tyrePrice))
        {
            Upgrades.NormalTyresUpgrade();
            Debug.Log("Changed To Normal Tyres");
            normalTyresButton.interactable = false;
            offRoadTyresButton.interactable = false;
            tyreBar2.SetActive(true);
            Doom.MoveDoom(storePrices.tyrePrice);
            DoomCurrencyCheck();
        }
    }

    // BUTTON
    public void OnClickChangeToOffRoadTyres()
    {
        AudioManager.audioManager.PlaySFX("Button");
        if(storePrices.canBuy(storePrices.tyrePrice))
        {
            Upgrades.OffRoadTyresUpgrade();
            Debug.Log("Changed To Off-Road Tyres");
            normalTyresButton.interactable = false;
            offRoadTyresButton.interactable = false;
            tyreBar.SetActive(true);
            Doom.MoveDoom(storePrices.tyrePrice);
            DoomCurrencyCheck();
        }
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
        if(storePrices.canBuy(storePrices.bumperPrice))
        {
            Upgrades.AuraBumperUpgrade();
            bumperButton.interactable = false;
            blackBar2.SetActive(true);
            Doom.MoveDoom(storePrices.bumperPrice);
            DoomCurrencyCheck();
        }
    }

    // BUTTON
    public void OnClickBuyTyreSpikes()
    {
        AudioManager.audioManager.PlaySFX("Button");
        if(storePrices.canBuy(storePrices.spikesPrice))
        {
            Upgrades.SpikesUpgrade();
            spikesButton.interactable = false;
            blackBar3.SetActive(true);
            Doom.MoveDoom(storePrices.spikesPrice);
            DoomCurrencyCheck();
        }
    }

    // BUTTON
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

    public void OnClickOpenTutorial()
    {
        AudioManager.audioManager.PlaySFX("Button");
        TutorialMenu.SetActive(true);
        HUD.SetActive(false);
    }

    public void OnClickCloseTutorial()
    {
        AudioManager.audioManager.PlaySFX("Button");
        TutorialMenu.SetActive(false);
        HUD.SetActive(true);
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
        PauseManager.ResumeGame();
    }

    public void OnClickCloseInfo()
    {
        AudioManager.audioManager.PlaySFX("Button");
        SpeedInfo.SetActive(false);
        AccelarationInfo.SetActive(false);
        ArmorInfo.SetActive(false);
        BoostInfo.SetActive(false);
        BumperInfo.SetActive(false);
        SpikesInfo.SetActive(false);
        TyresInfo.SetActive(false);

    }
    public void OnClickOpenInfoSpeed()
    {
        AudioManager.audioManager.PlaySFX("Button");
        SpeedInfo.SetActive(true);
        AccelarationInfo.SetActive(false);
        ArmorInfo.SetActive(false);
        BoostInfo.SetActive(false);
        BumperInfo.SetActive(false);
        SpikesInfo.SetActive(false);
        TyresInfo.SetActive(false);

    }

    public void OnClickOpenInfoAccelaration()
    {
        AudioManager.audioManager.PlaySFX("Button");
        AccelarationInfo.SetActive(true);
        SpeedInfo.SetActive(false);
        ArmorInfo.SetActive(false);
        BoostInfo.SetActive(false);
        BumperInfo.SetActive(false);
        SpikesInfo.SetActive(false);
        TyresInfo.SetActive(false);

    }
    public void OnClickOpenInfoArmor()
    {
        AudioManager.audioManager.PlaySFX("Button");
        ArmorInfo.SetActive(true);
        SpeedInfo.SetActive(false);
        AccelarationInfo.SetActive(false);
        BoostInfo.SetActive(false);
        BumperInfo.SetActive(false);
        SpikesInfo.SetActive(false);
        TyresInfo.SetActive(false);

    }
    public void OnClickOpenInfoBoost()
    {
        AudioManager.audioManager.PlaySFX("Button");
        BoostInfo.SetActive(true);
        SpeedInfo.SetActive(false);
        AccelarationInfo.SetActive(false);
        ArmorInfo.SetActive(false);
        BumperInfo.SetActive(false);
        SpikesInfo.SetActive(false);
        TyresInfo.SetActive(false);
    }
    public void OnClickOpenInfoBumper()
    {
        AudioManager.audioManager.PlaySFX("Button");
        BumperInfo.SetActive(true);
        SpeedInfo.SetActive(false);
        AccelarationInfo.SetActive(false);
        ArmorInfo.SetActive(false);
        BoostInfo.SetActive(false);
        SpikesInfo.SetActive(false);
        TyresInfo.SetActive(false);
    }
    public void OnClickOpenInfoSpikes()
    {
        AudioManager.audioManager.PlaySFX("Button");
        SpikesInfo.SetActive(true);
        SpeedInfo.SetActive(false);
        AccelarationInfo.SetActive(false);
        ArmorInfo.SetActive(false);
        BoostInfo.SetActive(false);
        BumperInfo.SetActive(false);
        TyresInfo.SetActive(false);

    }

    public void OnClickOpenInfoTyres()
    {
        AudioManager.audioManager.PlaySFX("Button");
        TyresInfo.SetActive(true);
        SpeedInfo.SetActive(false);
        AccelarationInfo.SetActive(false);
        ArmorInfo.SetActive(false);
        BoostInfo.SetActive(false);
        BumperInfo.SetActive(false);
        SpikesInfo.SetActive(false);

    }

}
