using UnityEngine;
using UnityEngine.UI;
using Unity.VisualScripting;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.IntegerTime;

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

    // Timer HUD
    float TimeT;
    public Text PlayedTime;

    //Score HUD
    public GameObject PlayerStartingPosition;
    float CurrentScore;
    public Text currentScore;
    public Text DistanceDrivenText;
    float distanceDriven;
    float HighScore;
    public Text highScore;



    void Start()
    {
        GameOverMenu.SetActive(false);
        GasStationMenu.SetActive(false);
    }

    
    void Update()
    {
        CalculateDoomDistance();
        Timer();
        PlayerDistanceDriven();
        ScoreCalculator();
        highScore.text = "High Score: " + HighScore.ToString(format: "F1");
    }

    // Makes the end menu appears -> TheDoom
    public void GameOver()
    {
        GameOverMenu.SetActive(true);

        if (CurrentScore > HighScore)
        {
            HighScore = CurrentScore;
            Debug.Log("New High Score");
        }
    }

    // BUTTON
    public void OnClickRestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        CurrentScore = 0;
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

    // Times playtime and displays it
    private void Timer()
    {
        TimeT += Time.deltaTime;
        PlayedTime.text = "Time: " + TimeT.ToString(format: "F1");
    }

    // Calculates how far the Player has driven and displays it
    private void PlayerDistanceDriven()
    {
        distanceDriven = Vector3.Distance(PlayerStartingPosition.transform.position, player.transform.position);
        DistanceDrivenText.text = "Distance driven: " + distanceDriven.ToString(format: "F0");
    }

    private void ScoreCalculator()
    {
        CurrentScore = distanceDriven + TimeT;
        currentScore.text = "Current Score: " + CurrentScore.ToString(format: "F1");
    }
    
}
