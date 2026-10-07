using UnityEngine;

public static class PauseManager
{
    public static bool GameIsPaused { get; private set; }

    public static void PauseGame()
    {
        Debug.Log("Game paused");
        GameIsPaused = true;
        Time.timeScale = 0f;
    }

    public static void ResumeGame()
    {
        Debug.Log("Game resumed");
        GameIsPaused = false;
        Time.timeScale = 1f;
        
    }


}
