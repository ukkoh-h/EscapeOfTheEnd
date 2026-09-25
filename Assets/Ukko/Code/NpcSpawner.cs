using System.Collections.Generic;
using UnityEngine;

public class NpcSpawner : MonoBehaviour
{
        public List<GameObject> wayPoints1;
        public List<GameObject> wayPoints2;
        public List<GameObject> wayPoints3;
        public List<GameObject> wayPoints4;
        public List<GameObject> wayPoints5;
        public List<GameObject> wayPoints6;
        public List<GameObject> npcOnRoute1;
        public List<GameObject> npcOnRoute2;
        public List<GameObject> npcOnRoute3;
        public List<GameObject> npcOnRoute4;
        public List<GameObject> npcOnRoute5;
        public List<GameObject> npcOnRoute6;
        private GameObject player;
        public GetPlayer playerGetter;
        private int carCount;

        private void Start()
        {
                player = playerGetter.GetPlayerGameobject();
                /*wayPoints1 = new List<GameObject>();
                wayPoints2 = new List<GameObject>();
                wayPoints3 = new List<GameObject>();
                wayPoints4 = new List<GameObject>();
                wayPoints5 = new List<GameObject>();
                wayPoints6 = new List<GameObject>();*/
                npcOnRoute1 = new List<GameObject>();
                npcOnRoute2 = new List<GameObject>();
                npcOnRoute3 = new List<GameObject>();
                npcOnRoute4 = new List<GameObject>();
                npcOnRoute5 = new List<GameObject>();
                npcOnRoute6 = new List<GameObject>();
        }

        private void Update()
        {
                if (wayPoints1.Count>0)CheckDistance();
        }

        private void CheckDistance()
        {

                if (wayPoints1[0].transform.position.z - player.transform.position.z <= 10)
                {
                        wayPoints1.RemoveAt(0);
                        wayPoints2.RemoveAt(0);
                        wayPoints3.RemoveAt(0);
                        wayPoints4.RemoveAt(0);
                        wayPoints5.RemoveAt(0);
                        wayPoints6.RemoveAt(0);
                }
        }
        public void AddWaypoints(int route, List<GameObject> waypoints)
        {
                switch (route)
                {
                        case 1:
                                foreach(GameObject i in waypoints)
                                {
                                                wayPoints1.Add(i);
                                                foreach(GameObject x in npcOnRoute1)
                                                {
                                                        x.GetComponent<NpcBehaviour>().AddWaypoint(i);
                                                }
                                }
                                break;
                        case 2:
                                foreach(GameObject i in waypoints)
                                {
                                        wayPoints2.Add(i);
                                        foreach(GameObject x in npcOnRoute2)
                                        {
                                                x.GetComponent<NpcBehaviour>().AddWaypoint(i);
                                        }
                                        
                                }
                                break;
                        case 3:
                                foreach(GameObject i in waypoints)
                                {
                                        wayPoints3.Add(i);
                                        foreach(GameObject x in npcOnRoute3)
                                        {
                                                x.GetComponent<NpcBehaviour>().AddWaypoint(i);
                                        }
                                }
                                break;
                        case 4:
                                foreach(GameObject i in waypoints)
                                {
                                        wayPoints4.Add(i);
                                        foreach(GameObject x in npcOnRoute4)
                                        {
                                                x.GetComponent<NpcBehaviour>().AddWaypoint(i);
                                        }
                                }
                                break;
                        case 5:
                                foreach(GameObject i in waypoints)
                                {
                                        wayPoints5.Add(i);
                                        foreach(GameObject x in npcOnRoute5)
                                        {
                                                x.GetComponent<NpcBehaviour>().AddWaypoint(i);
                                        }
                                }
                                break;
                        case 6:
                                foreach(GameObject i in waypoints)
                                {
                                        wayPoints6.Add(i);
                                        foreach(GameObject x in npcOnRoute6)
                                        {
                                                x.GetComponent<NpcBehaviour>().AddWaypoint(i);
                                        }
                                }
                                break;
                }
        }
        public List<GameObject> GetWaypoints()
        {
                return wayPoints1;
        }
        private void SpawnNpc()
        {
                
        }
        public void DespawnNotice(int carRoute, int carNumb)
        {
                
        }   
}
