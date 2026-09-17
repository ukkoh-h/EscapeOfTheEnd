using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// COMMINUCATES BETWEEN CODE SCRIPTS

public class LogicScript : MonoBehaviour
{
    public static LogicScript Instance;

    // connects UIManager to LogicScript
    public UIManager UIManager;

    // makes script not delete
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

    }

    void Start()
    {
        // Locates UIManager Script
        UIManager = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>();
    }

    void Update()
    {
        // If UIManager has dissapeared then relocate it
        if (!UIManager)
        {
            UIManager = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>();
        }
    }

    // Calls End Menu UI -> TheDoom
    public void GameOver()
    {
        UIManager.GetComponent<UIManager>().GameOver();
    }

    // Button for restart -> UI Manager
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Button for quit game -> UI Manager
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }

 

}
