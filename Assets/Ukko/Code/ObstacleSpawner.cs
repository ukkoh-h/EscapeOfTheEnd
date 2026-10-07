using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    // List gameobjectit vaan game objecteiksi ja random x positio
    public GameObject[] obstaclePrefabs;
    public bool splitRoad;
    private List<GameObject> spawnPointRows;
    public GameObject spawnPoint1;
    public GameObject spawnPoint2;
    public GameObject spawnPoint3;
    public GameObject spawnPoint4;
    public GameObject spawnPoint5;
    public GameObject spawnPoint6;
    public GameObject spawnPoint7;
    public GameObject spawnPoint8;
    public GameObject spawnPoint9;
    public GameObject spawnPoint10;
    private List<GameObject> spawnedObstacles;
    private int maximumSpawns = 7;
    void Start()
    {
        spawnPointRows = new List<GameObject>();
        spawnedObstacles = new List<GameObject>();
        spawnPointRows.Add(spawnPoint1);
        spawnPointRows.Add(spawnPoint2);
        spawnPointRows.Add(spawnPoint3);
        spawnPointRows.Add(spawnPoint4);
        spawnPointRows.Add(spawnPoint5);
        spawnPointRows.Add(spawnPoint6);
        spawnPointRows.Add(spawnPoint7);
        spawnPointRows.Add(spawnPoint8);
        spawnPointRows.Add(spawnPoint9);
        spawnPointRows.Add(spawnPoint10);
        SpawnObstacles();  
    }
    public void SpawnObstacles()
    {
        if(spawnPointRows.Count<maximumSpawns)maximumSpawns=spawnPointRows.Count;
        int numberToSpawn = Random.Range(3,maximumSpawns);
        for (int i = 0; i < numberToSpawn; i++)
        {
            GameObject spawnPoint = spawnPointRows[Random.Range(0,spawnPointRows.Count)];
            spawnPointRows.Remove(spawnPoint);
            int obstacleSelect = Random.Range(0,obstaclePrefabs.Length);
            float xPosition = spawnPoint.transform.position.x + Random.Range(-8.5f,8.5f);
            float zPosition = Random.Range(-10f,10f);
            float yRotation = Random.Range(-180f,180f);
            if (splitRoad)
            {
                if(Random.Range(0,2)>0) xPosition = spawnPoint.transform.position.x + Random.Range(-1.75f,1.75f);
                else xPosition = spawnPoint.transform.position.x * -1 + Random.Range(-1.75f,1.75f);
            }
            if(obstacleSelect == 0) 
            {
                yRotation = Random.Range(80f,100f);
                //Debug.Log(yRotation);
            }
            GameObject obstacle = Instantiate(obstaclePrefabs[obstacleSelect], new Vector3(spawnPoint.transform.position.x + xPosition, spawnPoint.transform.position.y+0.1f, spawnPoint.transform.position.z + zPosition), Quaternion.Euler(0, yRotation, 0));
            spawnedObstacles.Add(obstacle);
        }
    }
    /*public void DespawnObstacles()
    {
        foreach(GameObject i in spawnedObstacles)
        {
            spawnedObstacles.Remove(i);
            Destroy(i);
        }
    }*/
}
