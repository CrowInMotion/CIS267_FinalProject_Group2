using UnityEngine;

public class EnemyController : MonoBehaviour
{
    //Movement and rotation variables
    private Transform target;
    private Transform visionPivot;
    private Vector2 startPosition;
    private Vector3 startRotation;
    private Vector3 startVisionRotation;

    private bool startFlipX;
    public float moveSpeed;

    //Health variables
    public float health;
    
    //Attack variables
    public int attackDamage = 1;
    public float attackCooldown = 1f;
    private float attackTimer = 0f;

    //Animations and sprite variables
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    //Bools
    private bool isDead;
    private bool isPlayerDetected;
    private bool isSearchingForPlayer;
    private bool isPlayerInCloseRange;
    private bool isPlayerInVisionCone;

    //Variables based on time
    public float searchTimer;
    private float timer = 0f;

    //Attached to the enemy
    void Start()
    {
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

        animator = GetComponent<Animator>();

        isDead = false;
        isPlayerDetected = false;
        isSearchingForPlayer = false;
        isPlayerInCloseRange = false;
        isPlayerInVisionCone = false;

    }

    // Update is called once per frame
    void Update()
    {
        if (isDead)
        {
            return;
        }
        if (isPlayerInCloseRange)
        {
            attackTimer -= Time.deltaTime;

            if (attackTimer <= 0f)
            {
                attackPlayer();
                attackTimer = attackCooldown;
            }

            return;
        }
        if (isPlayerDetected)
        {
            moveTowardsPlayer();
        }

        //Timer for how long the enemy searches for the player
        else if (isSearchingForPlayer)
        {
            timer += Time.deltaTime;

            if (timer >= searchTimer)
            {
                timer = 0f;
                isSearchingForPlayer = false;
                //Debug.Log("Enemy stopped searching for player");
            }

            else
            {
                moveTowardsPlayer();
            }
        }

        //If enemy is not chasing or searching, return to start position
        else if (Vector2.Distance(transform.position, startPosition) > 0.001f)
        {
            resetPosition();
        }
    }

    private void moveTowardsPlayer()
    {
        if (target == null)
        {
            return;
        }

        //Enemy faces the player
        faceTarget(target.position);

        //Enemy moves towards the player
        transform.position = Vector2.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
    }

    private void resetPosition()
    {
        Debug.Log("Enemy is resetting their position");

        //Enemy faces their start position
        faceTarget(startPosition);

        //Enemy moves back to their start position
        transform.position = Vector2.MoveTowards(transform.position,startPosition,moveSpeed * Time.deltaTime);

        //Enemy position, rotation, vision cone direction, and sprite are reset to their start positions
        if (Vector2.Distance(transform.position, startPosition) <= 0.001f)
        {
            transform.position = startPosition;
            transform.eulerAngles = startRotation;
            visionPivot.localEulerAngles = startVisionRotation;
            spriteRenderer.flipX = startFlipX;
        }
    }

    //Called when player enters the vision colliders
    public void playerDetected()
    {
        isPlayerDetected = true;
        isSearchingForPlayer = false;
        timer = 0f;
    }

    //Called when player exits the vision colliders
    public void playerLost()
    {
        //Only triggers search if the player was detected
        if (isPlayerDetected)
        {
            isSearchingForPlayer = true;
            isPlayerDetected = false;
            timer = 0f;

            Debug.Log("Enemy is searching for player");
        }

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
        if (isDead)
        {
            return;
        }

        health -= damage;

        if (health < 0)
        {
            health = 0;
        }

        Debug.Log("Enemy took damage: " + damage);
        Debug.Log("Enemy health remaining: " + health);

        checkIfDead();
    }

    private void checkIfDead()
    {
        if (health <= 0)
        {
            isDead = true;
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
            spriteRenderer.flipX = false;
        }
        else if (direction.x > 0)
        {
            spriteRenderer.flipX = true;
        }
    }
    private void attackPlayer()
    {
        if (target == null)
        {
            return;
        }

        PlayerController playerController = target.GetComponent<PlayerController>();

        if (playerController != null)
        {
            Debug.Log("Enemy attacks player!");
            playerController.takeDamage(attackDamage);
        }
    }
}
