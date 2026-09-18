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

    // Makes the end menu appears -> TheDoom
    public void GameOver()
    {
        GameOverMenu.SetActive(true);
    }

    // BUTTON
    public void OnClickRestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // BUTTON
    public void OnClickQuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }

    // calculates doom distance to player and displays it
    public void CalculateDoomDistance()
    {
        
        float distance = Vector3.Distance(TheDoom.transform.position, player.transform.position);
        doomDistance.text = distance.ToString(format: "F0");
        _DoomDistanceSlider.value = distance;
        
    }

}
