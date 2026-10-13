using System.Collections;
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
        public GameObject[] npcPrefabs;
        public Material[] carColors;
        public float speedCheck = 20f;
        public int npcSpeed;
        private GameObject player;
        public GetPlayer playerGetter;
        private List<GameObject> way;
        private int carCount;
        private int maxCarCount = 16;
        private bool highSpeed;
        private bool notSpawning = true;
        private bool hasAura;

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
                if (carCount<maxCarCount&&notSpawning)SpawnNpc();
                if (!hasAura&&player.GetComponent<Player_movement>().CheckAura())
                {
                        hasAura = true;
                        AuraUpdate();
                }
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
        public List<GameObject> GetWaypoints(int route)
        {
                switch (route)
                {
                        case 0:
                                way = wayPoints1;
                        break;
                        case 1:
                                way = wayPoints1;
                        break;
                        case 2:
                                way = wayPoints1;
                        break;
                        case 3:
                                way = wayPoints1;
                        break;
                        case 4:
                                way = wayPoints1;
                        break;
                        case 5:
                                way = wayPoints1;
                        break;
                }
                return way;
        }
        private void SpawnNpc()
        {
                notSpawning = false;
                StartCoroutine(SpawningSequence());
                highSpeed = false;
                int route = Random.Range(0,6);
                int speed = Random.Range(npcSpeed-5,npcSpeed);
                float spawnPose = 0f;
                float frontBack = -50f;
                switch (route)
                {
                        case 0:
                                spawnPose = 8.5f;
                        break;
                        case 1:
                                spawnPose = 5.25f;
                        break;
                        case 2:
                                spawnPose = 1.75f;
                        break;
                        case 3:
                                spawnPose = -1.75f;
                        break;
                        case 4:
                                spawnPose = -5.25f;
                        break;
                        case 5:
                                spawnPose = -8.25f;
                        break;

                }
                if(player.GetComponent<Player_movement>().GetCurrentSpeed()>speedCheck)highSpeed=true;
                //Debug.Log(frontBack);
                if(highSpeed)frontBack=80f;
                if(speed<=npcSpeed-3)frontBack=80f;
                GameObject npc = Instantiate(npcPrefabs[Random.Range(0,npcPrefabs.Length)], new Vector3(spawnPose, 1.483333f, player.transform.position.z+frontBack), Quaternion.identity);
                npc.GetComponent<NpcBehaviour>().SetColor(carColors[Random.Range(0,carColors.Length)]);
                switch (route)
                {
                        case 0:
                                npcOnRoute1.Add(npc);
                                npc.GetComponent<NpcBehaviour>().StartUp(route, npcOnRoute1.Count-1, speed,wayPoints1, this, player.transform, hasAura);
                        break;
                        case 1:
                                npcOnRoute2.Add(npc);
                                npc.GetComponent<NpcBehaviour>().StartUp(route, npcOnRoute2.Count-1, speed,wayPoints2,this, player.transform, hasAura);
                        break;
                        case 2:
                                npcOnRoute3.Add(npc);
                                npc.GetComponent<NpcBehaviour>().StartUp(route, npcOnRoute3.Count-1, speed,wayPoints3,this, player.transform, hasAura);
                        break;
                        case 3:
                                npcOnRoute4.Add(npc);
                                npc.GetComponent<NpcBehaviour>().StartUp(route, npcOnRoute4.Count-1, speed,wayPoints4,this,player.transform, hasAura);
                        break;
                        case 4:
                                npcOnRoute5.Add(npc);
                                npc.GetComponent<NpcBehaviour>().StartUp(route, npcOnRoute5.Count-1, speed,wayPoints5,this, player.transform, hasAura);
                        break;
                        case 5:
                                npcOnRoute6.Add(npc);
                                npc.GetComponent<NpcBehaviour>().StartUp(route, npcOnRoute6.Count-1, speed,wayPoints6,this, player.transform, hasAura);
                        break;

                }
                carCount++;
        }
        private IEnumerator SpawningSequence()
        {
                yield return new WaitForSeconds(1.5f);
                notSpawning=true;
        }
        public void DespawnNotice(int carRoute, int carNumb)
        {
                int x = 0;
                carCount--;
                switch (carRoute)
                {
                        case 0:
                                npcOnRoute1.RemoveAt(carNumb);
                                foreach(GameObject i in npcOnRoute1)
                                {
                                        i.GetComponent<NpcBehaviour>().UpdateNumb(x);
                                        x++;
                                }
                                break;
                        case 1:
                                npcOnRoute2.RemoveAt(carNumb);
                                foreach(GameObject i in npcOnRoute2)
                                {
                                        i.GetComponent<NpcBehaviour>().UpdateNumb(x);
                                        x++;
                                }
                                break;
                        case 2:
                                npcOnRoute3.RemoveAt(carNumb);
                                foreach(GameObject i in npcOnRoute3)
                                {
                                        i.GetComponent<NpcBehaviour>().UpdateNumb(x);
                                        x++;
                                }
                                break;
                        case 3:
                                npcOnRoute4.RemoveAt(carNumb);
                                foreach(GameObject i in npcOnRoute4)
                                {
                                        i.GetComponent<NpcBehaviour>().UpdateNumb(x);
                                        x++;
                                }
                                break;
                        case 4:
                                npcOnRoute5.RemoveAt(carNumb);
                                foreach(GameObject i in npcOnRoute5)
                                {
                                        i.GetComponent<NpcBehaviour>().UpdateNumb(x);
                                        x++;
                                }
                                break;
                        case 5:
                                npcOnRoute6.RemoveAt(carNumb);
                                foreach(GameObject i in npcOnRoute6)
                                {
                                        i.GetComponent<NpcBehaviour>().UpdateNumb(x);
                                        x++;
                                }
                                break;
                }
        }
        public void RouteSwitch(int carRoute, int carNumb, GameObject npc)
        {
                int x = 0;
                int newRoute = Random.Range(0,6);
                switch (carRoute)
                {
                        case 0:
                                npcOnRoute1.RemoveAt(carNumb);
                                foreach(GameObject i in npcOnRoute1)
                                {
                                        i.GetComponent<NpcBehaviour>().UpdateNumb(x);
                                        x++;
                                }
                                break;
                        case 1:
                                npcOnRoute2.RemoveAt(carNumb);
                                foreach(GameObject i in npcOnRoute2)
                                {
                                        i.GetComponent<NpcBehaviour>().UpdateNumb(x);
                                        x++;
                                }
                                break;
                        case 2:
                                npcOnRoute3.RemoveAt(carNumb);
                                foreach(GameObject i in npcOnRoute3)
                                {
                                        i.GetComponent<NpcBehaviour>().UpdateNumb(x);
                                        x++;
                                }
                                break;
                        case 3:
                                npcOnRoute4.RemoveAt(carNumb);
                                foreach(GameObject i in npcOnRoute4)
                                {
                                        i.GetComponent<NpcBehaviour>().UpdateNumb(x);
                                        x++;
                                }
                                break;
                        case 4:
                                npcOnRoute5.RemoveAt(carNumb);
                                foreach(GameObject i in npcOnRoute5)
                                {
                                        i.GetComponent<NpcBehaviour>().UpdateNumb(x);
                                        x++;
                                }
                                break;
                        case 5:
                                npcOnRoute6.RemoveAt(carNumb);
                                foreach(GameObject i in npcOnRoute6)
                                {
                                        i.GetComponent<NpcBehaviour>().UpdateNumb(x);
                                        x++;
                                }
                                break;
                }
                switch (newRoute)
                {
                        case 0:
                                npcOnRoute1.Add(npc);
                                npc.GetComponent<NpcBehaviour>().UpdateRoute(newRoute);
                                npc.GetComponent<NpcBehaviour>().UpdateNumb(npcOnRoute1.Count-1);
                        break;
                        case 1:
                                npcOnRoute2.Add(npc);
                                npc.GetComponent<NpcBehaviour>().UpdateRoute(newRoute);
                                npc.GetComponent<NpcBehaviour>().UpdateNumb(npcOnRoute2.Count-1);
                        break;
                        case 2:
                                npcOnRoute3.Add(npc);
                                npc.GetComponent<NpcBehaviour>().UpdateRoute(newRoute);
                                npc.GetComponent<NpcBehaviour>().UpdateNumb(npcOnRoute3.Count-1);
                        break;
                        case 3:
                                npcOnRoute4.Add(npc);
                                npc.GetComponent<NpcBehaviour>().UpdateRoute(newRoute);
                                npc.GetComponent<NpcBehaviour>().UpdateNumb(npcOnRoute4.Count-1);
                        break;
                        case 4:
                                npcOnRoute5.Add(npc);
                                npc.GetComponent<NpcBehaviour>().UpdateRoute(newRoute);
                                npc.GetComponent<NpcBehaviour>().UpdateNumb(npcOnRoute5.Count-1);
                        break;
                        case 5:
                                npcOnRoute6.Add(npc);
                                npc.GetComponent<NpcBehaviour>().UpdateRoute(newRoute);
                                npc.GetComponent<NpcBehaviour>().UpdateNumb(npcOnRoute6.Count-1);
                        break;

                }
        }
        private void AuraUpdate()
        {
             foreach (var npc in npcOnRoute1)
             {
                npc.GetComponent<NpcBehaviour>().UpdateAuraSitsuation();
             }
                foreach (var npc in npcOnRoute2)
             {
                npc.GetComponent<NpcBehaviour>().UpdateAuraSitsuation();
             }
             foreach (var npc in npcOnRoute3)
             {
                npc.GetComponent<NpcBehaviour>().UpdateAuraSitsuation();
             }
             foreach (var npc in npcOnRoute4)
             {
                npc.GetComponent<NpcBehaviour>().UpdateAuraSitsuation();
             }
             foreach (var npc in npcOnRoute5)
             {
                npc.GetComponent<NpcBehaviour>().UpdateAuraSitsuation();
             }
             foreach (var npc in npcOnRoute6)
             {
                npc.GetComponent<NpcBehaviour>().UpdateAuraSitsuation();
             }   
             
        }  
}
