using UnityEngine;

public class MoveNavMesh : MonoBehaviour
{
    public GameObject navMeshPrefab;
    public GetPlayer playerGetter;
    private GameObject placedNavMesh;
    private GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        player = playerGetter.GetPlayerGameobject();
        if(placedNavMesh==null)placedNavMesh = Instantiate(navMeshPrefab, new Vector3(0, 0, 5000), Quaternion.identity);
    }

    public void ReplaceNavMesh()
    {
        if(player.transform.position.z>placedNavMesh.transform.position.z)
        {
            Destroy(placedNavMesh);
            placedNavMesh = Instantiate(navMeshPrefab, new Vector3(0, 0, player.transform.position.z+5000), Quaternion.identity);
        }
    }
}
