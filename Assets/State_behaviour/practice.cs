using UnityEngine;

public class Practice : MonoBehaviour
{
    public GameObject trafficLight;
    public GameObject platform;                      // ADD THIS
    private TrafficLightScript trafficLightScript;  // ADD THIS

    void Start()
    {
        trafficLightScript = trafficLight.GetComponent<TrafficLightScript>(); //want to fill in the field by getting the script through access of the component. 
    }

    void Update()
    {
        if (trafficLightScript != null)  // ADD null check
        {
          Color currentColor = trafficLightScript.cubeRenderer.material.color;

            if (currentColor == Color.green)
            {
                platform.SetActive(true);
            }
            else if (currentColor == Color.red)
            {
                platform.SetActive(false);
            }
        }
    }
}