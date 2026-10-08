using UnityEngine;

public class WheelSpikes : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {        
        if(other.CompareTag("movable"))other.GetComponent<NpcBehaviour>().WheelSpikeCheck(true);
    }
    private void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("movable"))other.GetComponent<NpcBehaviour>().WheelSpikeCheck(false);
    }
}
