//////////////////////////////////////////////////////

// Assignment/Lab/Project: Roll a Ball

//Name: Genevieve Greene

//Section: 2026FA.SGD.113.2171

//Instructor:Ven Lewis

// Date:11/23/2026

//////////////////////////////////////////////////////

using UnityEngine;

public class HealthSystem : MonoBehaviour
{

    public float currentHealth;

    public float maxHealth = 100f;
    
    public bool isDead = false;


    void Start()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (isDead)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Heal(20f);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            TakeDamage(20f);
        }
    }

    public void Heal(float amount)
    {
        if (isDead)
        {
            return;
        }
         
        float previousHealth = currentHealth; // what is current health before healing ?
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);// increase health w/o going past max
        float healthRegained = currentHealth - previousHealth; // how much health was regained
        Debug.Log("Player healed for" + healthRegained + "health!@!!@! Current health: " + currentHealth);
    }

    public void TakeDamage(float amount) // ouchhh
    {
        if (isDead)
        {
            return;
        }

        float previousHealth = currentHealth;
        currentHealth = Mathf.Max(currentHealth - amount, 0f);
        float damageTaken = previousHealth - currentHealth;
        Debug.Log("Player took" + damageTaken + " damage!! ouchhh. Current health: " +
                  currentHealth); // how much damage was taken + display

        if (currentHealth <= 0f)
        {
            Die(); // die if below or = 0 health
        }
    }

    public void Die()
        {
            if (isDead)
            {
                return;
            }
            isDead = true;
            Debug.Log("Player has dieeeedd!!!");
        }
    }
