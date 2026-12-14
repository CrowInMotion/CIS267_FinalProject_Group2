using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    //Physics variables
    private Rigidbody2D rb;

    //Projectile settings
    private float damage;
    private float maxRange;
    private Vector2 startPosition;

    //Prevents the projectile from damaging multiple enemies
    private bool hasHit = false;

    [SerializeField]
    private LayerMask wallLayer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    //Called by WeaponManager when the projectile is created
    public void initialize(Vector2 direction, float projectileDamage,
        float projectileSpeed, float projectileRange)
    {
        damage = projectileDamage;
        maxRange = projectileRange;

        //Stores the projectile's starting position
        startPosition = transform.position;

        //Applies movement to the projectile
        rb.linearVelocity = direction.normalized * projectileSpeed;
    }

    void Update()
    {
        //Destroys the projectile once it reaches maximum range
        if (Vector2.Distance(startPosition, transform.position) >= maxRange)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Ignores trigger colliders and prevents duplicate hits
        if (hasHit || collision.isTrigger)
        {
            return;
        }

        //Ignores the player
        if (collision.GetComponentInParent<PlayerController>() != null)
        {
            return;
        }

        //Checks if the projectile hit an enemy
        EnemyController enemyController =
            collision.GetComponentInParent<EnemyController>();

        if (enemyController != null)
        {
            hasHit = true;

            enemyController.takeDamage(damage);

            //Enemy investigates where the projectile came from
            enemyController.investigatePosition(startPosition);

            Debug.Log("Projectile hit enemy!");

            Destroy(gameObject);
            return;
        }

        //Checks if the projectile hit a wall
        if ((wallLayer.value & (1 << collision.gameObject.layer)) != 0)
        {
            hasHit = true;

            Destroy(gameObject);
        }
    }
}