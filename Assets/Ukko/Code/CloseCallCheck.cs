using UnityEngine;

public class CloseCallCheck : MonoBehaviour
{
    public NpcBehaviour npc;
    private void OnTriggerEnter(Collider other)
    {        
        if(other.CompareTag("Player"))npc.DangerCheck(true);
    }
    private void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))npc.DangerCheck(false);
    }
}