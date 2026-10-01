using UnityEngine;

public class OffroadObstacle : MonoBehaviour
{
    private void OnTiggerEnter(Collider other)
    {
        Debug.Log("Got Entered");
        //if(other.gameObject.CompareTag("Player"))other.gameObject.GetComponent<Player_movement>().
        if(other.gameObject.CompareTag("movable"))other.gameObject.GetComponent<NpcBehaviour>().EnteredOffroad(true);
    }
    private void OnTiggerExit(Collider other)
    {
        //if(other.gameObject.CompareTag("Player"))other.gameObject.GetComponent<Player_movement>().
        if(other.gameObject.CompareTag("movable"))other.gameObject.GetComponent<NpcBehaviour>().EnteredOffroad(false);
    }
}
