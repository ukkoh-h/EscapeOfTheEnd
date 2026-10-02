using UnityEngine;

public class OffroadObstacle : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Got Entered");
        //if(other.gameObject.CompareTag("Player"))other.gameObject.GetComponent<Player_movement>().
        if(other.CompareTag("movable"))other.gameObject.GetComponent<NpcBehaviour>().EnteredExitedOffroad(true);
    }
    private void OnTriggerExit(Collider other)
    {
        //if(other.gameObject.CompareTag("Player"))other.gameObject.GetComponent<Player_movement>().
        if(other.CompareTag("movable"))other.gameObject.GetComponent<NpcBehaviour>().EnteredExitedOffroad(false);
    }
}
