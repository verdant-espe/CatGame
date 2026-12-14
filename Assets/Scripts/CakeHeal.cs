using UnityEngine;

public class CakeHeal : MonoBehaviour
{
    // References player's health in BadCatHealth
    private BadCatHealth playerHealth;

    // Sets healing limit for cake
    public int healthRegen = 2;

    private void Start()
    {
        playerHealth = GameObject.Find("BadCat").GetComponent<BadCatHealth>();
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Player" && playerHealth.health < 3)
        {
            // Cake heals player by 2 hearts
            playerHealth.HealthRegen(healthRegen);

            // Destroys fruit when player touches it
            Destroy(gameObject);
        }
    }
}
