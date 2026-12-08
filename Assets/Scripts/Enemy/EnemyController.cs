using System.Threading;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyController : MonoBehaviour
{
    private Transform target;
    private Vector2 startPosition;
    public float moveSpeed;
    public float health;

    private Animator animator;
    private bool isDead;
    private SpriteRenderer spriteRenderer;

    private bool isPlayerDetected;
    private bool isSearchingForPlayer;

    public float searchTimer;
    private float timer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //get a reference to the player
        target = GameObject.FindGameObjectWithTag("Player").transform;
        startPosition = transform.position;
        animator = GetComponent<Animator>();
        isDead = false;
        isPlayerDetected = false;
        isSearchingForPlayer = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead)
        {
            return;
        }

        if (isPlayerDetected)
        {
            moveTowardsPlayer();
        }

        else if (isSearchingForPlayer)
        {
            timer += Time.deltaTime;

            if (timer >= searchTimer)
            {
                timer = 0f;
                isSearchingForPlayer = false;
                Debug.Log("Enemy stopped searching for player");
            }

            else
            {
                moveTowardsPlayer();
            }
        }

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
        
        transform.position = Vector2.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
        faceTarget(target.position);
    }

    private void resetPosition()
    {
        if (target == null)
        {
            return;
        }

        Debug.Log("Enemy is resetting their position");
        transform.position = Vector2.MoveTowards(transform.position, startPosition, moveSpeed * Time.deltaTime);
        faceTarget(startPosition);

        if (Vector2.Distance(transform.position, startPosition) <= 0f)
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
    }

    public void playerDetected()
    {
        isPlayerDetected = true;
        isSearchingForPlayer = false;
        timer = 0f;
    }

    public void playerLost()
    {
        isSearchingForPlayer = true;
        isPlayerDetected = false;
        timer = 0f;
    }

    private void takeDamage(float damage)
    {
        health -= damage;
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
        if (target != null)
        {
            if (transform.position.x > target.x)
            {
                transform.eulerAngles = new Vector3(0, 0, 0);
            }
            else if (transform.position.x < target.x)
            {
                transform.eulerAngles = new Vector3(0, 180, 0);
            }
        }
    }
}
