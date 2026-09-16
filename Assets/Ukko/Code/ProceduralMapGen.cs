using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ProceduralMapGen : MonoBehaviour
{
    public GameObject[] tilePrefabs;
    [SerializeField] private int maxTileCount = 3;
    private int currentTileCount = 0;
    [SerializeField] private float zPos;
    private float tileLength = 500;
    private List<GameObject> placedTiles;

    public Transform player;
    //public TMP_Text distanceText;

    private void Start()
    {
        zPos -= 500;
        placedTiles = new List<GameObject>();
        PlaceTile();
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
            DestroyTiles();
            PlaceTile();
        }
    }

    public void DestroyTiles()
    {
        if (placedTiles.Count > 0)
        {
            GameObject tileToRemove = placedTiles[0]; // Get the first tile in the list
            placedTiles.RemoveAt(0); // Remove it from the list
            Destroy(tileToRemove); // Destroy the GameObject
            currentTileCount--;
        }
    }

    public void PlaceTile()
    {
        for(int i = currentTileCount; i < maxTileCount; i++)
        {
            GameObject tile = Instantiate(tilePrefabs[Random.Range(0,tilePrefabs.Length)], new Vector3(0, 0, zPos), Quaternion.identity);
            placedTiles.Add(tile);
            zPos += tileLength;
            currentTileCount++;
        }
    }
}
