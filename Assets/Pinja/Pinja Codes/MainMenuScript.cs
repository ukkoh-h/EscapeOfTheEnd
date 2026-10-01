using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuScript : MonoBehaviour
{

    public GameObject MainMenu;
    public GameObject Settings;
    public GameObject Credits;

    public Button StartButton;
    public Button SettingsButton;
    public Button CreditsButton;
    public Button QuitButton;


    void Start()
    {
        MainMenu.SetActive(true);
    }

    // BUTTON
    public void OnClickMoveToCarSelection()
    {
        SceneManager.LoadScene("TEST MainScene");
    }

    // BUTTON
    public void OnClickQuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }

    // BUTTON
    public void OnClickShowSettings()
    {
        Settings.SetActive(true);
        StartButton.interactable = false;
        SettingsButton.interactable = false;
        CreditsButton.interactable = false;
        QuitButton.interactable = false;
    }

    // BUTTON
    public void OnClickCloseSettingsMenu()
    {
        Settings.SetActive(false);
        StartButton.interactable = true;
        SettingsButton.interactable = true;
        CreditsButton.interactable = true;
        QuitButton.interactable = true;
    }

    // BUTTON
    public void OnClickShowCredits()
    {
        Credits.SetActive(true);
        StartButton.interactable = false;
        SettingsButton.interactable = false;
        CreditsButton.interactable = false;
        QuitButton.interactable = false;
    }

    // BUTTON
    public void OnClickCloseCreditsMenu()
    {
        Credits.SetActive(false);
        StartButton.interactable = true;
        SettingsButton.interactable = true;
        CreditsButton.interactable = true;
        QuitButton.interactable = true;
    }


}
