using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class PinjaLogicScript : MonoBehaviour
{
    public static PinjaLogicScript LogicScript;

    //Score stuff
    public float CurrentScore;
    public float HighScore;

    public float PriceToPay;

    //Distance
    public float distanceDriven;
    public GameObject theDoom;
    public GameObject player;
    public GameObject PlayerStartingPosition;
    public float distance;

    // Timer
    public float TimeT;
    public float TimeD;

    //Connects
    public UIManager UIManager;
    public TheDoom DoomScript;

    private void Awake()
    {
        if (LogicScript == null)
        {
            LogicScript = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

    }

    void Start()
    {
        UIManager = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>();
        player = GameObject.FindGameObjectWithTag("Player");
        theDoom = GameObject.FindGameObjectWithTag("TheDoom");
        DoomScript = GameObject.FindGameObjectWithTag("TheDoom").GetComponent<TheDoom>();
        PlayerStartingPosition = GameObject.FindGameObjectWithTag("PlayerStartingPosition");
    }

    
    void Update()
    {

        CheckIfExists();
        CalculateDoomDistance();
       // CalculateTimeUntilDoom();
        Timer();
        PlayerDistanceDriven();
        ScoreCalculator();

    }

    void CheckIfExists()
    {
        if (!UIManager)
        {
            UIManager = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>();
        }
        if (!DoomScript)
        {
            DoomScript = GameObject.FindGameObjectWithTag("TheDoom").GetComponent<TheDoom>();
        }
        if (!player)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }
        if (!theDoom)
        {
            theDoom = GameObject.FindGameObjectWithTag("TheDoom");
        }
        if (!PlayerStartingPosition)
        {
            PlayerStartingPosition = GameObject.FindGameObjectWithTag("PlayerStartingPosition");
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        CurrentScore = 0;
        TimeT = 0;
        PauseManager.ResumeGame();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }

    // Makes the end menu appears -> TheDoom
    public void GameOver()
    {

        PauseManager.PauseGame();
        UIManager.GetComponent<UIManager>().gameOver();
           

        if (CurrentScore > HighScore)
        {
            HighScore = CurrentScore;
            Debug.Log("New High Score");
        }
    }

    // Calculates player score
    private void ScoreCalculator()
    {
        CurrentScore = distanceDriven + TimeT;
    }

    // Times playtime
    private void Timer()
    {
        TimeT += Time.deltaTime;
    }

    // Calculates how far the Player has driven
    private void PlayerDistanceDriven()
    {
        distanceDriven = Vector3.Distance(PlayerStartingPosition.transform.position, player.transform.position);
    }

    // calculates doom distance to player
    public void CalculateDoomDistance()
    {
        if (PauseManager.GameIsPaused == false)
        {
            distance = theDoom.transform.position.z - player.transform.position.z;
            distance = Mathf.Abs(distance + 4.25f);
        }
        
    }

    // calculates time till doom reatches player
  /*  public void CalculateTimeUntilDoom()
    {
        if (PauseManager.GameIsPaused == false)
        {
            TimeD = distance / (DoomScript.baseSpeed + DoomScript.accelaration);
            //TimeD = distance / DoomScript.currentSpeed;
        }
    } */

    public void MoveDoomByBuying()
    {

    }
}
