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

    public Button StartButton;
    public Button SettingsButton;
    public Button CreditsButton;
    public Button QuitButton;

    public Button musicButton;
    public Button sfxButton;
    public Sprite musicSprite;
    public Sprite musicMuteSprite;
    public Sprite sfxSprite;
    public Sprite sfxMuteSprite;

    public Transform MenuCamera;


    void Start()
    {
        MainMenu.SetActive(true);
    }

    // BUTTON
    public void OnClickMoveToCarSelection()
    {
        MoveCamera();
        AudioManager.audioManager.PlaySFX("Button");
        MainMenu.SetActive(false);
        CarSelection.SetActive(true);
    }

    public void OnClickGoBack()
    {
        MoveCameraBack();
        AudioManager.audioManager.PlaySFX("Button");
        MainMenu.SetActive(true);
        CarSelection.SetActive(false);
    }

    public void OnClickStartGame()
    {
        SceneManager.LoadScene("Car selection menu");
        AudioManager.audioManager.PlaySFX("Button");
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
    }

    public void MoveCamera()
    {
        MenuCamera.transform.Rotate(0, -90, 0);
    }

    public void MoveCameraBack()
    {
        MenuCamera.transform.Rotate(0, 90, 0);
    }


}
