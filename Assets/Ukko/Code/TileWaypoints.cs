using System.Collections.Generic;
using UnityEngine;

public class TileWaypoints : MonoBehaviour
{
    public List<GameObject> wayPoints1;
    public List<GameObject> wayPoints2;
    public List<GameObject> wayPoints3;
    public List<GameObject> wayPoints4;
    public List<GameObject> wayPoints5;
    public List<GameObject> wayPoints6;
        
    public void SetUp(NpcSpawner spawner)
    {
        if (wayPoints1.Count !=0)spawner.AddWaypoints(1, wayPoints1);
        /*if (wayPoints1.Count !=0)spawner.AddWaypoints(2, wayPoints2);
        if (wayPoints1.Count !=0)spawner.AddWaypoints(3, wayPoints3);
        if (wayPoints1.Count !=0)spawner.AddWaypoints(4, wayPoints4);
        if (wayPoints1.Count !=0)spawner.AddWaypoints(5, wayPoints5);
        if (wayPoints1.Count !=0)spawner.AddWaypoints(6, wayPoints6);*/
    } 
}
