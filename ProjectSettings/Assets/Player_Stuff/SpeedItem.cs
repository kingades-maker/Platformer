using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedItem : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SuperSpeed speedScript = other.GetComponent<SuperSpeed>();
            if (speedScript != null)
            {
                speedScript.Fast();
                Destroy(gameObject);
            }
        }
    }
}
