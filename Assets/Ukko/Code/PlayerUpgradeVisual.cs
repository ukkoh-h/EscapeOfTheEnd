using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerUpgradeVisual : MonoBehaviour
{
    public List<GameObject> spikes;
    public List<GameObject> offRoadWheels;
    public List<GameObject> roadAirlessWheels;
    public List<GameObject> armor;
    public GameObject aura;
    public GameObject nitro1;
    public GameObject nitro2;
    private bool offroad;
    
    public void AddSpikes()
    {
        foreach (var spike in spikes)
        {
            spike.SetActive(true);
        }
    }
    public void AddArmor()
    {
        foreach (var arm in armor)
        {
            arm.SetActive(true);
        }
    }
    public void SwitchTires()
    {
        if (offroad)
        {
            foreach (var tire in offRoadWheels)
            {
                tire.SetActive(false);
            }
            foreach (var tire in roadAirlessWheels)
            {
                tire.SetActive(true);
            }
            offroad = false;
        } else
        {
            foreach (var tire in offRoadWheels)
            {
                tire.SetActive(true);
            }
            foreach (var tire in roadAirlessWheels)
            {
                tire.SetActive(false);
            }
            offroad = true;
        }
    }
    public void AddAura()
    {
        aura.SetActive(true);
    }
    public void OnOffNitro(bool onOff)
    {
        nitro1.SetActive(onOff);
        nitro2.SetActive(onOff);
    }
}
