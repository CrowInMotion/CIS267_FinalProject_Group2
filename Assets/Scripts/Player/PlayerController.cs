using System.Collections;
using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed;
    private float originalMoveSpeed;

    [Header("Boost Settings")]
    public float speedBoostMultiplier = 2f;
    public float damageBoostMultiplier = 2f;
    public bool isSpeedBoosted = false;
    public bool isDamageBoosted = false;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 moveVelocity;

    //Variables related to player status
    private bool isDead;
    private bool isVisible;

    [Header("Armor Settings")]
    public int maxArmor = 1;
    public int currentArmor = 0;

    //Variables related to animations
    private Animator animator;

    //variables related to combat
    [Header("Combat Settings")]

    [Header("Health UI")]
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text armorText;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip hurtSound;
    [SerializeField] private AudioClip deathSound;

    public int maxHealth;
    public int currentHealth;
    private bool canTakeDamage = true;
    private SpriteRenderer spriteRenderer;
    public float flashDuration = 0.1f;

    //variables related to items
    [SerializeField]
    private TMP_Text goldText;
    private CollectableController collController;
    private bool invisActive = false;

    public int gold = 0;

    //placeholder for inventory testing. can be made more intricate in the future if needed
    public int healthPotions = 0;

    //Attached to player
    //Handles physics to move player up, down, left, and right
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        collController = GetComponent<CollectableController>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        isDead = false;
        isVisible = false;
        originalMoveSpeed = moveSpeed;
        updateGoldUI();
        updateHealthUI();
    }

    void Update()
    {
        if (Time.timeScale == 0f || isDead)
        {
            return;
        }

        movePlayer();

        if (Input.GetKeyDown(KeyCode.H))
        {
            takeDamage(1);
            Debug.Log("Current Health: " + currentHealth);
        }
    }


    //Performs physics here
    private void FixedUpdate()
    {
        //Apply the physics to the player
        rb.linearVelocity = moveVelocity;
    }

    private void movePlayer()
    {
        //Get input from the user
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        flipSprite(moveX);

        //Change animation depending on if player is currently moving
        if (moveX != 0 || moveY != 0)
        {
            animator.SetBool("isWalking", true);
        }
        else
        {
            animator.SetBool("isWalking", false);
        }

        moveInput = new Vector2(moveX, moveY).normalized;
        moveVelocity = moveInput * moveSpeed;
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
            Debug.Log("Player entered light");
            if(!invisActive)
            {
                isVisible = true;
            }
        }

        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Light"))
        {
            Debug.Log("Player exited light");
            isVisible = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

    }

    private void OnCollisionExit2D(Collision2D collision)
    {

    }

    //Combat related functions
    public void takeDamage(int amount)
    {
        if (!canTakeDamage || isDead || amount <= 0)
        {
            return;
        }

        //Armor absorbs damage before health
        if (currentArmor > 0)
        {
            int absorbedDamage = Mathf.Min(currentArmor, amount);

            currentArmor -= absorbedDamage;
            amount -= absorbedDamage;

            Debug.Log("Armor absorbed: " + absorbedDamage);
        }

        //Remaining damage is applied to health
        currentHealth -= amount;

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        Debug.Log("Health remaining: " + currentHealth);
        Debug.Log("Armor remaining: " + currentArmor);

        checkDeath();

        if (!isDead)
        {
            StartCoroutine(damageFlash());
            StartCoroutine(damageCooldown());
            GameSoundEffects.playSound(hurtSound, transform.position);
        }
    }

    public void heal(int amount)
    {
        if (isDead || amount <= 0)
        {
            return;
        }

        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        updateHealthUI();
        Debug.Log("Current Health: " + currentHealth);
    }

    public bool addArmor(int amount)
    {
        if (isDead || currentArmor >= maxArmor || amount <= 0)
        {
            return false;
        }

        currentArmor += amount;

        if (currentArmor > maxArmor)
        {
            currentArmor = maxArmor;
        }

        updateHealthUI();
        Debug.Log("Armor increased: " + currentArmor);

        return true;
    }
    private void checkDeath()
    {
        if(currentHealth <= 0)
        {
            //death
            Debug.Log("YOU DIED");

            isDead = true;
            GameSoundEffects.playSound(deathSound, transform.position);

            //Ensures the player sprite is visible upon death
            spriteRenderer.enabled = true;

            //Stops player movement
            moveVelocity = Vector2.zero;
            rb.linearVelocity = Vector2.zero;

            //Hides the equipped weapon
            transform.Find("WeaponHoldPoint").gameObject.SetActive(false);

            //Allows the death animation to play even if time stops
            animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            animator.SetBool("isWalking", false);
            animator.SetBool("isDead", true);

            //Time is stopped which prompts GUIButtonHandler to show the menu
            Time.timeScale = 0f;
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
        updateGoldUI();
        Debug.Log("Gold collected! Current gold: " + gold);
    }

    private void updateGoldUI()
    {
        goldText.text = "x " + gold;
    }
    private void updateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "Health: " + currentHealth + " / " + maxHealth;
        }

        if (armorText != null)
        {
            armorText.text = "Armor: " + currentArmor + " / " + maxArmor;
        }
    }
    public void subtractGold(int g)
    {
        gold -= g;
        updateGoldUI();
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
    public void speedBoost(float duration)
    {
        if (!isSpeedBoosted)
        {
            StartCoroutine(speedBoostTimer(duration));
        }
    }

    private IEnumerator speedBoostTimer(float duration)
    {
        isSpeedBoosted = true;

        moveSpeed = originalMoveSpeed * speedBoostMultiplier;

        Debug.Log("Speed Boost Activated!");

        yield return new WaitForSeconds(duration);

        moveSpeed = originalMoveSpeed;
        isSpeedBoosted = false;

        Debug.Log("Speed Boost Ended!");
    }
    public void damageBoost(float duration)
    {
        if (!isDamageBoosted)
        {
            StartCoroutine(damageBoostTimer(duration));
        }
    }

    private IEnumerator damageBoostTimer(float duration)
    {
        isDamageBoosted = true;

        Debug.Log("Damage Boost Activated!");

        yield return new WaitForSeconds(duration);

        isDamageBoosted = false;

        Debug.Log("Damage Boost Ended!");
    }
    private IEnumerator damageFlash()
    {
        spriteRenderer.enabled = false;

        yield return new WaitForSecondsRealtime(flashDuration);

        spriteRenderer.enabled = true;
    }

    public void useInvisibilityPotion()
    {
        isVisible = false;
        invisActive = true;

        //makes sprite transparent
        Color c = spriteRenderer.color;
        c.a = 0.4f;
        spriteRenderer.color = c;

        StartCoroutine(invisibilityDuration());
    }

    private IEnumerator invisibilityDuration()
    {
        yield return new WaitForSeconds(5f);

        isVisible = true;
        invisActive = false;

        //back to normal
        Color c = spriteRenderer.color;
        c.a = 1f;
        spriteRenderer.color = c;

    }

}