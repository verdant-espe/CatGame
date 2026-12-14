using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BadCatHealth : MonoBehaviour
{
    // Creates a public int for health
    public int health;

    // Creates a public int for the number of hearts
    public int maxHearts;

    // Accesses heart sprites on UI
    public Image[] hearts;

    // Tells if the player has died
    public bool isPlayerDead;

    // Creates a public int for the full heart sprite
    public Sprite fullHeart;

    // Creates a public int for the empty heart sprite
    public Sprite emptyHeart;

    // References animator
    [SerializeField] private Animator animator;

    // References animator
    [SerializeField] private BadCatController controller;

    private void Start()
    {
        // Assigns animator to Animator component
       animator = GetComponent<Animator>();
        // assigns controller to BadCatController
        controller = GameObject.Find("BadCat").GetComponent<BadCatController>();

        // Player is alive on start
        isPlayerDead = false;
    }

    //Makes sure player does not have more health than number of hearts
    private void FixedUpdate()
    {
        if(health > maxHearts)
        {
            health = maxHearts;
        }
    }

    private void Update()
    {
        // Loop runs as long as i is less than number of hearts
        for (int i = 0; i < hearts.Length; i++)
        {
            // if i is less than health, display full heart
            if(i < health)
            {
                hearts[i].sprite = fullHeart;
            }
            // Else, display empty heart
            else
            {
                hearts[i].sprite = emptyHeart;
            }

            // If i is less than number of hearts, make heart of index i visible
            if (i < maxHearts)
            {
                hearts[i].enabled = true;
            }
            // Else, hide hearts
            else
            {
                hearts[i].enabled = false;
            }
        }

    }

    // Keeps track of damage player takes
    public void TakeDamage(int damgAmount)
    {
        // Item deals player 1 damage
        health -=damgAmount;

        animator.SetTrigger("DoHurt");

        // If health is less than 0, player dies
        if (health <= 0)
        {
            isPlayerDead = true;
            controller.enabled = false;
            animator.SetTrigger("DoDeath");
            StartCoroutine(PlayDeathAnim());
        }
    }

    // Keeps track of health regeneration
    public void HealthRegen(int healthRegenAmount)
    {
        health += healthRegenAmount;
    }

    public void Respawn()
    {
        // Reloads the scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    IEnumerator PlayDeathAnim()
    {
        // If player dies, play death animation for five seconds before destroying
        while (isPlayerDead == true)
        {
            yield return new WaitForSeconds(2.0f);
            Respawn();
        }
    }
}
