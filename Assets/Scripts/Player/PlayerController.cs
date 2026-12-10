using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{


    [Header("Movement Settings")]
    public float moveSpeed;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 moveVelocity;

    private bool isVisible;

    //variables related to combat
    [Header("Combat Settings")]
    public int maxHealth;
    public int currentHealth;
    private bool canTakeDamage = true;

    //variables related to items
    private CollectableController collController;
    public int gold = 0;
    //placeholder for inventory testing. can be made more intricate in the future if needed
    public int healthPotions = 0;

    //Attached to player
    //Handles physics to move player up, down, left, and right
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        isVisible = false;
        currentHealth = maxHealth;
        collController = GetComponent<CollectableController>();
    }

    //Get player movement here
    //We will use update to get user input
    void Update()
    {
        //Get input from the user
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        //flipSprite(moveX);

        moveInput = new Vector2(moveX, moveY).normalized;
        moveVelocity = moveInput * moveSpeed;

        //damage test
        if (Input.GetKeyDown(KeyCode.H))
        {
            takeDamage(1);

            Debug.Log("Current Health: " + currentHealth);
        }
        drinkPotion();
    }


    //Performs physics here
    private void FixedUpdate()
    {
        //Apply the physics to the player
        rb.linearVelocity = moveVelocity;
    }

    private void flipSprite(float moveX)
    {
        //MoveX will be positive or negative depending on if the players moves left or right
        if (moveX > 0)
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
        else if (moveX < 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
    }

    public bool isPlayerVisible()
    {
        return isVisible;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Light"))
        {
            Debug.Log("Player entered torchlight");
            isVisible = true;
        }

        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Light"))
        {
            Debug.Log("Player exited torchlight");
            isVisible = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        //enemy collision detection. currently its for taking damage but that could be moved to
        //the enemy and this made into dealing damage if we want
        if(collision.gameObject.CompareTag("Enemy"))
        {
            //Debug.Log("You were attacked");
            takeDamage(1);
        }

    }

    private void OnCollisionExit2D(Collision2D collision)
    {

    }

    //Combat related functions
    private void takeDamage(int amount)
    {
        if(!canTakeDamage)
        {
            return;
        }

        currentHealth -= amount;
        
        checkDeath();
        StartCoroutine(damageCooldown());
    }

    public void heal(int h)
    {
        currentHealth += h;
        Debug.Log("Current Health: " + currentHealth);
    }

    private void checkDeath()
    {
        if(currentHealth <= 0)
        {
            //death
            Debug.Log("YOU DIED");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private IEnumerator damageCooldown()
    {
        canTakeDamage = false;
        yield return new WaitForSeconds(1);
        canTakeDamage = true;
    }

    //Item related functions
    public void addGold(int g)
    {
        gold += g;
    }

    public void addHealthPotion()
    {
        healthPotions++;
    }

    private void drinkPotion()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if(healthPotions > 0)
            {
                healthPotions--;
                heal(2);
            }
        }
    }

}
