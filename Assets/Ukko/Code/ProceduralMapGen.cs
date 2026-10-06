using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//https://github.com/striderzz/Unity-Endless-Runner-Procedural-Generation/blob/main/Assets/PlatformGenerator.cs

public class ProceduralMapGen : MonoBehaviour
{
    public GameObject[] cityTilePrefabs;
    //public GameObject[] desertTilePrefabs;
    public GameObject cityGasStationTilePrefab;
    //public GameObject desertGasStationTilePrefab;
    private int maxTileCount = 3;
    private int currentTileCount = 0;
    private int currentGasStationTileCount = 0;
    private int tilesBeforeGastation = 3;
    private int gasStationsSpawned = 1;
    private int biomeCount = 0;
    public float zPos;
    //tweak numbers
    private float tileLength = 500;
    private float gasStationTileLength = 300;
    private List<GameObject> placedTiles;
    private List<GameObject> placedGasStationTiles;
    //private List<GameObject> waypoints;
    private bool city;

    public GameObject player;
    public NpcSpawner npcSpawner;
    public MoveNavMesh navMover;
    public GetPlayer playerGetter;
    //public TMP_Text distanceText;

    private void Start()
    {
        if(player==null) player = playerGetter.GetPlayerGameobject();
        zPos -= 750;
        placedTiles = new List<GameObject>();
        placedGasStationTiles = new List<GameObject>(); 
        PlaceCityTile();
        PlaceCityGasStationTile();
    }

    private void Update()
    {
        CheckDistance();
        //distanceText.text = Mathf.FloorToInt(player.transform.position.z).ToString() + " M";
    }

    public void CheckDistance()
    {
        if (Mathf.Abs(zPos - player.transform.position.z) < 750)
        {
            //if(biomeCount >= 20) city =! city;
            DestroyTiles();
            /*if(city)*/PlaceCityTile();//else PlaceDesertTile();
            if (tilesBeforeGastation <= 0) /*if(city)*/ PlaceCityGasStationTile(); /*else PlaceDesertGasStationTile()*/;
            if (currentGasStationTileCount >= 3) DestroyGasStationTile();
        }
    }

    public void DestroyTiles()
    {
        if (placedTiles.Count > 0)
        {
            GameObject tileToRemove = placedTiles[0]; // Get the first tile in the list
            placedTiles.RemoveAt(0); // Remove it from the list
            //tileToRemove.GetComponent<ObstacleSpawner>().DespawnObstacles();
            Destroy(tileToRemove); // Destroy the GameObject
            currentTileCount--;
        }
    }
    public void DestroyGasStationTile()
    {
        if (placedGasStationTiles.Count > 0)
        {
            GameObject gasStationTileToRemove = placedGasStationTiles[0];
            placedGasStationTiles.RemoveAt(0);
            Destroy(gasStationTileToRemove);
            currentGasStationTileCount--;
        }
    }

    public void PlaceCityTile()
    {
        for(int i = currentTileCount; i < maxTileCount; i++)
        {
            zPos += tileLength;
            GameObject tile = Instantiate(cityTilePrefabs[Random.Range(0,cityTilePrefabs.Length)], new Vector3(0, 0, zPos), Quaternion.identity);
            placedTiles.Add(tile);
            if(tile.GetComponent<TileWaypoints>()!=null)tile.GetComponent<TileWaypoints>().SetUp(npcSpawner);
            //if(tile.GetComponent<ObstacleSpawner>()!=null)tile.GetComponent<ObstacleSpawner>().SpawnObstacles();
            tilesBeforeGastation--;
            biomeCount++;
            currentTileCount++;
        }
    }
    /*public void PlaceDesertTile()
    {
        for(int i = currentTileCount; i < maxTileCount; i++)
        {
            zPos += tileLength;
            GameObject tile = Instantiate(desertTilePrefabs[Random.Range(0,desertTilePrefabs.Length)], new Vector3(0, 0, zPos), Quaternion.identity);
            placedTiles.Add(tile);
            if(tile.GetComponent<TileWaypoints>()!=null)tile.GetComponent<TileWaypoints>().SetUp(npcSpawner);
            tilesBeforeGastation--;
            biomeCount++;
            currentTileCount++;
        }
    }*/
    public void PlaceCityGasStationTile()
    {
        zPos += tileLength;
        GameObject gasStationTile = Instantiate(cityGasStationTilePrefab, new Vector3(0, 0, zPos), Quaternion.identity);
        placedGasStationTiles.Add(gasStationTile);
        if(gasStationTile.GetComponent<TileWaypoints>()!=null&&npcSpawner!=null)gasStationTile.GetComponent<TileWaypoints>().SetUp(npcSpawner);
        if(gasStationTile.GetComponent<NavMeshMoveTrigger>()!=null&&navMover!=null)gasStationTile.GetComponent<NavMeshMoveTrigger>().SetUp(player, navMover);
        zPos -= gasStationTileLength;
        gasStationsSpawned++;
        if(gasStationsSpawned<20)tilesBeforeGastation = gasStationsSpawned; else tilesBeforeGastation = 20;
        currentGasStationTileCount++;
    }
    /*public void PlaceDesertGasStationTile()
    {
        zPos += tileLength;
        GameObject gasStationTile = Instantiate(desertGasStationTilePrefab, new Vector3(0, 0, zPos), Quaternion.identity);
        placedGasStationTiles.Add(gasStationTile);
        if(gasStationTile.GetComponent<TileWaypoints>()!=null&&npcSpawner!=null)gasStationTile.GetComponent<TileWaypoints>().SetUp(npcSpawner);
        if(gasStationTile.GetComponent<NavMeshMoveTrigger>()!=null&&navMover!=null)gasStationTile.GetComponent<NavMeshMoveTrigger>().SetUp(player, navMover);
        zPos -= gasStationTileLength;
        gasStationsSpawned++;
        if(gasStationsSpawned<20)tilesBeforeGastation = gasStationsSpawned; else tilesBeforeGastation = 20;
        currentGasStationTileCount++;
    }*/
}
