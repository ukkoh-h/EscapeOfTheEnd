using UnityEngine;

public class BullshitStuff : MonoBehaviour
{
    public static BullshitStuff Bullshit;

    private void Awake()
    {
        if (Bullshit == null)
        {
            Bullshit = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }



    }
}
