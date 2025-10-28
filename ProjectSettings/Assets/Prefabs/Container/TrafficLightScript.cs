using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class TrafficLightScript : MonoBehaviour
{
    public Renderer cubeRenderer;

    // UnityEvent that will notify listeners when color changes
    public UnityEvent<Color> onColorChanged;

    void Awake()
    {
        onColorChanged = new UnityEvent<Color>();
    }

    void Start()
    {
        cubeRenderer = GetComponent<Renderer>();
        // Start the coroutine
        StartCoroutine(TrafficLightCycle());
    }
    IEnumerator TrafficLightCycle()
    {
        while (true) // Infinite loop
        {
            // RED light
            cubeRenderer.material.color = Color.red;
            Debug.Log("RED");
            onColorChanged.Invoke(Color.red);
            yield return new WaitForSeconds(2f);

            // YELLOW light
            cubeRenderer.material.color = Color.yellow;
            Debug.Log("YELLOW");
            onColorChanged.Invoke(Color.yellow);
            yield return new WaitForSeconds(2f);

            // GREEN light
            cubeRenderer.material.color = Color.green;
            Debug.Log("GREEN");
            onColorChanged.Invoke(Color.green);
            yield return new WaitForSeconds(2f);
        }
    }
}