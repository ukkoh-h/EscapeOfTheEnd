using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    // List gameobjectit vaan game objecteiksi ja random x positio
    public GameObject[] obstaclePrefabs;
    private List<List<GameObject>> spawnPointRows;
    public List<GameObject> spawnPointsRow1;
    public List<GameObject> spawnPointsRow2;
    public List<GameObject> spawnPointsRow3;
    public List<GameObject> spawnPointsRow4;
    public List<GameObject> spawnPointsRow5;
    public List<GameObject> spawnPointsRow6;
    public List<GameObject> spawnPointsRow7;
    public List<GameObject> spawnPointsRow8;
    public List<GameObject> spawnPointsRow9;
    public List<GameObject> spawnPointsRow10;
    private List<GameObject> spawnedObstacles;
    private int maximumSpawns = 7;
    void Start()
    {
        spawnPointRows = new List<List<GameObject>>();
        spawnedObstacles = new List<GameObject>();
        if(spawnPointsRow1!=null)spawnPointRows.Add(spawnPointsRow1);
        spawnPointRows.Add(spawnPointsRow2);
        spawnPointRows.Add(spawnPointsRow3);
        spawnPointRows.Add(spawnPointsRow4);
        /*spawnPointRows.Add(spawnPointsRow5);
        spawnPointRows.Add(spawnPointsRow6);
        spawnPointRows.Add(spawnPointsRow7);
        spawnPointRows.Add(spawnPointsRow8);
        spawnPointRows.Add(spawnPointsRow9);
        spawnPointRows.Add(spawnPointsRow10);*/
        SpawnObstacles();  
    }
    public void SpawnObstacles()
    {
        if(spawnPointRows.Count<maximumSpawns)maximumSpawns=spawnPointRows.Count;
        int numberToSpawn = Random.Range(3,maximumSpawns);
        for (int i = 0; i < numberToSpawn; i++)
        {
            List<GameObject> spawnPoints = spawnPointRows[Random.Range(0,spawnPointRows.Count)];
            spawnPointRows.Remove(spawnPoints);
            GameObject spawn = spawnPoints[Random.Range(0,spawnPoints.Count)];
            //spawnPoints.Remove(spawn);
            GameObject obstacle = Instantiate(obstaclePrefabs[Random.Range(0,obstaclePrefabs.Length)], spawn.transform.position, Quaternion.Euler(0, Random.Range(-180,180), 0));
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
