using UnityEngine;

public static class PauseManager
{
    public static bool GameIsPaused { get; private set; }

    public static void PauseGame()
    {
        GameIsPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    public static void ResumeGame()
    {
        GameIsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        
    }


}
