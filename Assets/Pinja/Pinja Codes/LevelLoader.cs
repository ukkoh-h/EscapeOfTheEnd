using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public Animator transition;


    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartTransition()
    {

        Transition();
       
    }

    IEnumerator Transition()
    {
        // Start transition animation
        transition.SetTrigger("FadeOut");

        // Wait for animation to finish
        yield return new WaitForSeconds(1);

        // Load next scene
        SceneManager.LoadScene("TESTMainScene");
    }
}
