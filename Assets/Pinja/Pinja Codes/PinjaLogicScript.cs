using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class PinjaLogicScript : MonoBehaviour
{
    public static PinjaLogicScript LogicScript;

    public Rigidbody rb;

    //Score stuff
    public float CurrentScore;
    public float HighScore;

    //Distance
    public float distanceDriven;
    public GameObject TheDoom;
    public GameObject player;
    public GameObject PlayerStartingPosition;
    public float distance;

    // Timer
    public float TimeT;

    //Connect to UI Manager
    public UIManager UIManager;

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
        TheDoom = GameObject.FindGameObjectWithTag("TheDoom");
        PlayerStartingPosition = GameObject.FindGameObjectWithTag("PlayerStartingPosition");
    }

    
    void Update()
    {
        if (!UIManager)
        {
            UIManager = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>();
        }
        if (!player)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }
        if (!TheDoom)
        {
            TheDoom = GameObject.FindGameObjectWithTag("TheDoom");
        }
        if (!PlayerStartingPosition)
        {
            PlayerStartingPosition = GameObject.FindGameObjectWithTag("PlayerStartingPosition");
        }

        CalculateDoomDistance();
        Timer();
        PlayerDistanceDriven();
        ScoreCalculator();

        if (Input.GetKeyDown(KeyCode.F))
        {
            rb.angularVelocity = Vector3.zero;
            rb.linearVelocity = Vector3.zero;
            rb.rotation = Quaternion.identity;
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
            distance = TheDoom.transform.position.z - player.transform.position.z;
            distance = Mathf.Abs(distance + 4.25f);
        }
        
    }

    public void ResetPlayer()
    {
        rb.angularVelocity = Vector3.zero;
        rb.linearVelocity = Vector3.zero;
        rb.rotation = Quaternion.identity;
    }


}
