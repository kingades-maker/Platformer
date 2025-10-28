using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI; // Add this line!

public class PlayerHealth : MonoBehaviour
{
    public float health = 100f;
    public float maxHealth = 100f;
    public Image healthBarFill; // Reference to your FILL image

    void Start()
    {
        // Initialize the health bar
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = health / maxHealth;
        }
    }

    void Update()
    {
        // Update the fill amount based on current health
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = health / maxHealth;
        }
    }

    public void PlayerHeal()
    {
        health += 10;
        if (health > maxHealth)
        {
            health = maxHealth; // Cap at max health
        }
    }

    public void damagePlayer()
    {
        health -= 10 * Time.deltaTime;
        if (health <= 0)
        {
            
            Destroy(gameObject);
        }
    }
}