using UnityEngine;

public class NavMeshMoveTrigger : MonoBehaviour
{
    private GameObject player;
    private MoveNavMesh navMover;
    private void OnTriggerEnter(Collider other) 
    {
        //Debug.Log("Trying to move navMesh");
        if(other.GetComponent<GameObject>()==player)
        {
            //Debug.Log("Trying to move navMesh");
            if(navMover!=null)navMover.ReplaceNavMesh();
        }
    }
    public void SetUp(GameObject p, MoveNavMesh m)
    {
        player=p;
        navMover=m;
    }
}
