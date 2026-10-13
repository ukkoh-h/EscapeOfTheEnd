using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuScript : MonoBehaviour
{

    public Slider _musicSlider, _sfxSlider;

    public GameObject MainMenu;
    public GameObject CarSelection;
    public GameObject Settings;
    public GameObject Credits;
    public GameObject TutorialMenu;

    public GameObject Car_1onScreen;
    public GameObject Car_2onScreen;
    public GameObject Car_3onScreen;

    public GameObject Car_1;
    public GameObject Car_2;
    public GameObject Car_3;
    public GameObject FallingCar;

    public Button StartButton;
    public Button SettingsButton;
    public Button CreditsButton;
    public Button QuitButton;
    public Button TutorialButton;


    // Settings Menu
    public Button musicButton;
    public Button sfxButton;
    public Sprite musicSprite;
    public Sprite musicMuteSprite;
    public Sprite sfxSprite;
    public Sprite sfxMuteSprite;


    void Start()
    {
        MainMenu.SetActive(true);
        CarSelection.SetActive(false);
        TutorialMenu.SetActive(false);

        Physics.gravity = new Vector3(0, 0f, 0);
    }

    // BUTTON
    public void OnClickMoveToCarSelection()
    {
        AudioManager.audioManager.PlaySFX("Button");

        Physics.gravity = new Vector3(0, -50f, 0);

        MainMenu.SetActive(false);
        CarSelection.SetActive(true);
        Car_1onScreen.SetActive(true);
        FallingCar.SetActive(true);
        
    }

    public void OnClickGoBack()
    {
        AudioManager.audioManager.PlaySFX("Button");
        MainMenu.SetActive(true);
        CarSelection.SetActive(false);
        Car_1onScreen.SetActive(false);
        Car_2onScreen.SetActive(false);
        Car_3onScreen.SetActive(false);
        Car_1.SetActive(false);
        Car_2.SetActive(false);
        Car_3.SetActive(false);
        FallingCar.SetActive(false);
        Physics.gravity = new Vector3(0, -9.81f, 0);
    }


    // BUTTON
    public void OnClickQuitGame()
    {
        AudioManager.audioManager.PlaySFX("Button");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }

    // BUTTON
    public void OnClickShowSettings()
    {
        AudioManager.audioManager.PlaySFX("Button");
        Settings.SetActive(true);
        StartButton.interactable = false;
        SettingsButton.interactable = false;
        CreditsButton.interactable = false;
        QuitButton.interactable = false;
        TutorialButton.interactable = false;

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
        Settings.SetActive(false);
        StartButton.interactable = true;
        SettingsButton.interactable = true;
        CreditsButton.interactable = true;
        QuitButton.interactable = true;
        TutorialButton.interactable = true;
    }

    // BUTTON
    public void OnClickShowCredits()
    {
        AudioManager.audioManager.PlaySFX("Button");
        Credits.SetActive(true);
        StartButton.interactable = false;
        SettingsButton.interactable = false;
        CreditsButton.interactable = false;
        QuitButton.interactable = false;
        TutorialButton.interactable = false;
    }

    // BUTTON
    public void OnClickCloseCreditsMenu()
    {
        AudioManager.audioManager.PlaySFX("Button");
        Credits.SetActive(false);
        StartButton.interactable = true;
        SettingsButton.interactable = true;
        CreditsButton.interactable = true;
        QuitButton.interactable = true;
        TutorialButton.interactable = true;
    }

    // BUTTON
    public void OnClickCar1()
    {
        AudioManager.audioManager.PlaySFX("Button");
        Car_1onScreen.SetActive(true);
        Car_2onScreen.SetActive(false);
        Car_3onScreen.SetActive(false);
        Car_1.SetActive(true);
        Car_2.SetActive(false);
        Car_3.SetActive(false);
        FallingCar.SetActive(false);
    }

    // BUTTON
    public void OnClickCar2()
    {
        AudioManager.audioManager.PlaySFX("Button");
        Car_1onScreen.SetActive(false);
        Car_2onScreen.SetActive(true);
        Car_3onScreen.SetActive(false);
        Car_1.SetActive(false);
        Car_2.SetActive(true);
        Car_3.SetActive(false);
        FallingCar.SetActive(false);
    }

    // BUTTON
    public void OnClickCar3()
    {
        AudioManager.audioManager.PlaySFX("Button");
        Car_1onScreen.SetActive(false);
        Car_2onScreen.SetActive(false);
        Car_3onScreen.SetActive(true);
        Car_1.SetActive(false);
        Car_2.SetActive(false);
        Car_3.SetActive(true);
        FallingCar.SetActive(false);
    }

    public void OnClickOpenTutorial()
    {
        TutorialMenu.SetActive(true);
        AudioManager.audioManager.PlaySFX("Button");
        StartButton.interactable = false;
        SettingsButton.interactable = false;
        CreditsButton.interactable = false;
        QuitButton.interactable = false;
        TutorialButton.interactable = false;
    }


    // BUTTON
    public void OnClickCloseTutorialMenu()
    {
        AudioManager.audioManager.PlaySFX("Button");
        TutorialMenu.SetActive(false);
        StartButton.interactable = true;
        SettingsButton.interactable = true;
        CreditsButton.interactable = true;
        QuitButton.interactable = true;
        TutorialButton.interactable = true;
    }



}
