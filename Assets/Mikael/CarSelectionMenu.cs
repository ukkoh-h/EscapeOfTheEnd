using UnityEngine;
using UnityEngine.SceneManagement;
  
using UnityEngine.UI; 

public class CarSelectionMenu : MonoBehaviour
{

    [Header("Vehicle Data Assets")]
    public VehicleData vehicleOption1;
    public VehicleData vehicleOption2;
    public VehicleData vehicleOption3;

    [Header("UI Buttons")]
    public Button button1;
    public Button button2;
    public Button button3;

    [Header("Scene Setup")]
    public string gameplaySceneName = "Mikaelin_leikkikenttä"; 

    void Start()
    {
        
        if (Stattit.instance != null)
        {
            DontDestroyOnLoad(Stattit.instance.gameObject);
        }

       
        if (button1 != null && vehicleOption1 != null)
            button1.onClick.AddListener(() => SelectAndStart(vehicleOption1));

        if (button2 != null && vehicleOption2 != null)
            button2.onClick.AddListener(() => SelectAndStart(vehicleOption2));

        if (button3 != null && vehicleOption3 != null)
            button3.onClick.AddListener(() => SelectAndStart(vehicleOption3));
    }

    void SelectAndStart(VehicleData selectedVehicle)
    {
        if (Stattit.instance != null)
        {

            Stattit.instance.LoadVehicleStats(selectedVehicle);


            SceneManager.LoadScene(gameplaySceneName);


            AudioManager.audioManager.PlaySFX("Button");

            Physics.gravity = new Vector3(0, -9.81f, 0);
        }
    }
    }