using UnityEngine;

public class EnemyController : MonoBehaviour
{
    //Enemy search varaibles
    private Transform target;
    private Transform visionPivot;
    private Vector2 startPosition;
    private Vector3 startRotation;
    private Vector3 startVisionRotation;
    private Vector2 lastKnownPosition;
    private bool isReturningToStart = false;

    private bool startFlipX;
    public float moveSpeed;

    [Header("Sound Effects")]
    [SerializeField] 
    private AudioClip hurtSound;
    [SerializeField] 
    private AudioClip deathSound;

    //Collision variables
    private Rigidbody2D rb;
    [SerializeField]
    private LayerMask wallLayer;

    //Health variables
    public float health;
    
    //Attack variables
    public int attackDamage = 1;
    public float attackCooldown = 1f;
    private float attackTimer = 0f;
    private float attackAnimationTimer = 0f;
    private float attackAnimationDuration = 0.4f;

    //Variables related to stunning
    private bool isStunned = false;
    private float stunTimer = 0f;

    //Animations and sprite variables
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Transform weaponHoldPoint;
    private SpriteRenderer weaponSpriteRenderer;
    private Vector3 startWeaponPosition;
    private bool startWeaponFlipX;

    //Gold drop settings
    [Header("Gold Drop Settings")]
    [SerializeField] private GameObject goldPrefab;
    [SerializeField] private int minGoldDrop = 1;
    [SerializeField] private int maxGoldDrop = 3;
    [SerializeField] private float goldDropRadius = 0.5f;

    //Bools
    private bool isDead;
    private bool isPlayerDetected;
    private bool isSearchingForPlayer;
    private bool isPlayerInCloseRange;
    private bool isPlayerInVisionCone;

    //Variables based on time
    public float searchTimer;
    private float timer = 0f;

    //Game over variables
    [SerializeField]
    private GUIButtonHandler guiButtonHandler;

    //Attached to the enemy
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //Get a reference to the player
        target = GameObject.FindGameObjectWithTag("Player").transform;

        //This works because VisionPivot is a child of the enemy
        visionPivot = transform.Find("VisionPivot");

        //Store the enemy sprite
        spriteRenderer = GetComponent<SpriteRenderer>();

        //Stores the start positions and rotations
        startPosition = transform.position;
        startRotation = transform.eulerAngles;
        startVisionRotation = visionPivot.localEulerAngles;
        startFlipX = spriteRenderer.flipX;

        //Stores the weapon hold point and its original position
        weaponHoldPoint = transform.Find("WeaponHoldPoint");
        weaponSpriteRenderer = weaponHoldPoint.GetComponent<SpriteRenderer>();
        startWeaponPosition = weaponHoldPoint.localPosition;
        startWeaponFlipX = weaponSpriteRenderer.flipX;

        animator = GetComponent<Animator>();

        isDead = false;
        isPlayerDetected = false;
        isSearchingForPlayer = false;
        isPlayerInCloseRange = false;
        isPlayerInVisionCone = false;

    }

    //Update is called once per frame
    void Update()
    {
        if (isDead)
        {
            return;
        }

        //Handles the enemy's stun duration
        if (isStunned)
        {
            stunTimer -= Time.deltaTime;
            
            if (stunTimer <= 0f)
            {
                stunTimer = 0f;
                isStunned = false;
            }
            
            return;
        }

        //Updates attack cooldown
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
        }

        //Updates attack animation timer
        if (attackAnimationTimer > 0f)
        {
            attackAnimationTimer -= Time.deltaTime;

            if (attackAnimationTimer <= 0f)
            {
                animator.SetBool("isAttacking", false);
            }
        }

        //Only attacks if the player is detected and within close range
        if (isPlayerInCloseRange && isPlayerDetected)
        {
            if (attackTimer <= 0f)
            {
                attackPlayer();
                attackTimer = attackCooldown;
            }
        }

        else
        {
            animator.SetBool("isAttacking", false);
        }
    }

    void FixedUpdate()
    {
        if (isDead || isStunned)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (isPlayerDetected)
        {
            moveTowardsPlayer();
        }
        else if (isSearchingForPlayer)
        {
            searchForPlayer();
        }
        else if (isReturningToStart ||
                 Vector2.Distance(rb.position, startPosition) > 0.05f)
        {
            resetPosition();
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }

        //Updates the walking animation based on movement
        if (rb.linearVelocity.sqrMagnitude > 0.001f)
        {
            animator.SetBool("isWalking", true);
        }
        else
        {
            animator.SetBool("isWalking", false);
        }
    }

    private void moveTowardsPlayer()
    {
        if (target == null)
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("isWalking", false);
            return;
        }

        //Stores the player's last known position
        lastKnownPosition = target.position;

        //Direction to move is based off last known position and enemy current position
        Vector2 direction = (lastKnownPosition - rb.position).normalized;

        //Enemy faces the last known position of the player
        faceTarget(lastKnownPosition);

        //Enemy moves towards the player
        rb.linearVelocity = direction * moveSpeed;
    }

    //Enemy searches for the player
    private void searchForPlayer()
    {
        timer += Time.fixedDeltaTime;

        if (timer >= searchTimer)
        {
            timer = 0f;
            isSearchingForPlayer = false;
            animator.SetBool("isWalking", false);
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            moveTowardsLastKnownPosition();
        }
    }

    //Enemy moves towards the last known position of the player
    private void moveTowardsLastKnownPosition()
    {
        Vector2 direction = lastKnownPosition - rb.position;

        if (direction.magnitude > 0.05f)
        {
            faceTarget(lastKnownPosition);

            rb.linearVelocity = Vector2.ClampMagnitude(direction / Time.fixedDeltaTime, moveSpeed);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("isWalking", false);
        }
    }

    //Enemy returns to start position after losing sight of the player
    private void resetPosition()
    {
        //Checks if the enemy has reached its starting position
        if (Vector2.Distance(rb.position, startPosition) <= 0.05f)
        {
            rb.linearVelocity = Vector2.zero;

            //Restores original direction
            transform.eulerAngles = startRotation;
            visionPivot.localEulerAngles = startVisionRotation;
            spriteRenderer.flipX = startFlipX;

            //Restores original weapon position and direction
            weaponHoldPoint.localPosition = startWeaponPosition;
            weaponSpriteRenderer.flipX = startWeaponFlipX;

            isReturningToStart = false;
            return;
        }

        //Only displays the message when the enemy begins returning
        if (!isReturningToStart)
        {
            isReturningToStart = true;
            Debug.Log(gameObject.name + " is returning to its starting position");
        }

        faceTarget(startPosition);

        Vector2 direction = startPosition - rb.position;

        rb.linearVelocity = Vector2.ClampMagnitude(direction / Time.fixedDeltaTime, moveSpeed);
    }

    public bool hasLineOfSight(Vector2 playerPosition)
    {
        RaycastHit2D hit = Physics2D.Linecast(transform.position,playerPosition,wallLayer);

        //Checks if a wall is obstructing the enemy's vision
        if (hit.collider != null)
        {
            return false;
        }

        return true;
    }

    //Called when player enters the vision colliders
    public void playerDetected()
    {
        isPlayerDetected = true;
        isSearchingForPlayer = false;
        isReturningToStart = false;
        timer = 0f;

        if (target != null)
        {
            lastKnownPosition = target.position;
        }
    }

    //Called when player exits the vision colliders
    public void playerLost()
    {
        if (isPlayerDetected)
        {
            isSearchingForPlayer = true;
            isPlayerDetected = false;
            timer = 0f;

            Debug.Log("Enemy is searching for player");
        }
    }

    public void investigatePosition(Vector2 position)
    {
        if (isDead || isPlayerDetected)
        {
            return;
        }

        //Stores the position the enemy will investigate
        lastKnownPosition = position;

        //Updates the enemy's current state
        isSearchingForPlayer = true;
        isReturningToStart = false;

        //Resets the search timer
        timer = 0f;

        Debug.Log(gameObject.name + " is investigating an attack!");
    }

    public bool getIsPlayerDetected()
    {
        return isPlayerDetected;
    }

    public bool getIsSearchingForPlayer()
    {
        return isSearchingForPlayer;
    }

    //Called by CloseRangeVisionController when player enters or exits its collider
    public void setCloseRangeDetection(bool detected)
    {
        if (isPlayerInCloseRange != detected)
        {
            isPlayerInCloseRange = detected;
            updateDetection();
        }
    }

    //Called by VisionConeChecker when player enters or exits its collider
    public void setVisionConeDetection(bool detected)
    {
        if (isPlayerInVisionCone != detected)
        {
            isPlayerInVisionCone = detected;
            updateDetection();
        }
    }

    private void updateDetection()
    {
        if (isDead)
        {
            return;
        }

        //If either the player is in close range or in the vision cone (and visible) call playerDetected
        if (isPlayerInCloseRange || isPlayerInVisionCone)
        {
            playerDetected();
        }
        else
        {
            playerLost();
        }
    }

    public void takeDamage(float damage)
    {
        if (isDead || damage <= 0f)
        {
            return;
        }

        health -= damage;

        if (health < 0)
        {
            health = 0;
        }

        //Plays the hurt sound if the enemy survives
        if (health > 0 && hurtSound != null)
        {
            GameSoundEffects.playSound(hurtSound, transform.position);
        }

        Debug.Log("Enemy took damage: " + damage);
        Debug.Log("Enemy health remaining: " + health);

        checkIfDead();
    }

    private void checkIfDead()
    {
        if (health <= 0 && !isDead)
        {
            isDead = true;

            //Plays the enemy death sound
            if (deathSound != null)
            {
                GameSoundEffects.playSound(deathSound, transform.position);
            }

            //Stops enemy movement
            rb.linearVelocity = Vector2.zero;

            //Resets enemy detection
            isPlayerDetected = false;
            isSearchingForPlayer = false;
            isPlayerInCloseRange = false;
            isPlayerInVisionCone = false;

            //Updates enemy animation
            animator.SetBool("isWalking", false);
            animator.SetBool("isAttacking", false);
            animator.SetBool("isDead", true);

            //Disables all enemy colliders, including child colliders
            Collider2D[] colliders = GetComponentsInChildren<Collider2D>();

            foreach (Collider2D enemyCollider in colliders)
            {
                enemyCollider.enabled = false;
            }

            //Hides the enemy's vision cone and close-range indicator
            visionPivot.gameObject.SetActive(false);
            dropGold();

            //Notifies GUIButtonHandler that an enemy has died
            if (guiButtonHandler != null)
            {
                guiButtonHandler.enemyDefeated();
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Enemy collides with player");
        }
    }

    private void faceTarget(Vector2 target)
    {
        Vector2 direction = target - (Vector2)transform.position;

        if (direction.sqrMagnitude < 0.0001f)
        {
            return;
        }

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        //visionPivot is rotated allowing the vision cone to move in the target direction
        visionPivot.localEulerAngles = new Vector3(0, 0, angle + 180f);

        //Flips the sprite depending on target direction
        if (direction.x < 0)
        {
            spriteRenderer.flipX = true;
 
        }
        else if (direction.x > 0)
        {
            spriteRenderer.flipX = false;
        }

        //Flips the weapon position and sprite
        flipWeapon();
    }

    private void flipWeapon()
    {
        Vector3 weaponPosition = startWeaponPosition;

        if (spriteRenderer.flipX != startFlipX)
        {
            weaponPosition.x = -startWeaponPosition.x;
            weaponSpriteRenderer.flipX = !startWeaponFlipX;
        }
        else
        {
            weaponSpriteRenderer.flipX = startWeaponFlipX;
        }

        weaponHoldPoint.localPosition = weaponPosition;
    }

    private void attackPlayer()
    {
        if (target == null || isDead)
        {
            return;
        }

        if (!isPlayerInCloseRange || !isPlayerDetected)
        {
            return;
        }

        PlayerController playerController = target.GetComponent<PlayerController>();

        if (playerController != null)
        {
            Debug.Log("Enemy attacks player!");
            animator.SetBool("isAttacking", true);
            attackAnimationTimer = attackAnimationDuration;
            playerController.takeDamage(attackDamage);
        }
    }

    public void stunEnemy(float duration)
    {
        if (isDead || duration <= 0f)
        {
            return;
        }

        isStunned = true;
        stunTimer = Mathf.Max(stunTimer, duration);

        //Stops enemy movement
        rb.linearVelocity = Vector2.zero;

        //Stops enemy animations
        animator.SetBool("isWalking", false);
        animator.SetBool("isAttacking", false);

        attackAnimationTimer = 0f;

        Debug.Log(gameObject.name + " has been stunned!");
    }

    private void dropGold()
    {
        int goldAmount = Random.Range(minGoldDrop, maxGoldDrop + 1);

        for (int i = 0; i < goldAmount; i++)
        {
            //Randomizes the position of each gold pickup
            Vector2 offset = Random.insideUnitCircle * goldDropRadius;

            Vector2 spawnPosition = (Vector2)transform.position + offset;

            Instantiate(goldPrefab, spawnPosition, Quaternion.identity);
        }

        Debug.Log("Enemy dropped " + goldAmount + " gold!");
    }
}
