using UnityEngine;

public class ResponsivePlatform : MonoBehaviour
{
    public GameObject cubeObject; // Drag your cube here in Inspector

    private Renderer platformRenderer;
    private Collider platformCollider;
    private TrafficLightScript cubeScript;

    void Start()
    {
        // Get the platform's components
        platformRenderer = GetComponent<Renderer>();
        platformCollider = GetComponent<Collider>();

        // Get the cube's script
        cubeScript = cubeObject.GetComponent<TrafficLightScript>();

        // Subscribe to the cube's color change event
        cubeScript.onColorChanged.AddListener(OnCubeColorChanged);

        Debug.Log("Platform subscribed to cube successfully!");
    }

    void OnCubeColorChanged(Color newColor)
    {
        Debug.Log("Platform received color: " + newColor);

        // Platform visible and solid on GREEN and YELLOW
        // Platform invisible and non-solid on RED

        if (newColor == Color.green || newColor == Color.yellow)
        {
            platformRenderer.enabled = true;
            platformCollider.enabled = true;
            Debug.Log("Platform: VISIBLE");
        }
        else if (newColor == Color.red)
        {
            platformRenderer.enabled = false;
            platformCollider.enabled = false;
            Debug.Log("Platform: HIDDEN");
        }
    }

    void OnDestroy()
    {
        // Unsubscribe from the event to prevent memory leaks
        if (cubeScript != null)
        {
            cubeScript.onColorChanged.RemoveListener(OnCubeColorChanged);
        }
    }
}