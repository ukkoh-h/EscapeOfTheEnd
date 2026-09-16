using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public GameObject GameOverMenu;
   // public GameObject SettingsMenu;
    
    void Start()
    {
        GameOverMenu.SetActive(false);
       // settingsMenu.SetActive(false);
    }

    
    void Update()
    {
        
    }

    // On collosion(Game over) the end Menu appears -> LogicScript
    public void GameOver()
    {
        GameOverMenu.SetActive(true);
    }

    public void RestartGame()
    {
        LogicScript.Instance.RestartGame();
    }
}
