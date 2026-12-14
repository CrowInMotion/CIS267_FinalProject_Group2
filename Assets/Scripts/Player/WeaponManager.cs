using UnityEngine;
using System.Collections.Generic;

public class WeaponManager : MonoBehaviour
{
    public enum WeaponType
    {
        Melee,
        Stun,
        Ranged
    }

    [System.Serializable]
    public class WeaponSettings
    {
        public string weaponName;
        public Sprite weaponSprite;
        public Sprite weaponIcon;
        public WeaponType weaponType;

        public float hitRate;
        public float damage;
        public float attackRange;

        //Variables related to stun weapons
        public float stunDuration = 3f;
        public GameObject stunEffectPrefab;
        public float stunEffectDuration = 0.5f;

        //Variables related to ranged weapons
        public GameObject projectilePrefab;
        public float projectileSpeed = 8f;
        public AudioClip attackSound;
    }

    [SerializeField]
    private WeaponSettings[] weapons;

    [SerializeField]
    private Transform weaponHoldPoint;

    private WeaponSettings currentWeapon;
    private SpriteRenderer weaponSpriteRenderer;
    private Animator weaponAnimator;

    //Variables related to attacking
    private float attackTimer = 0f;

    [SerializeField]
    private float attackAnimationDuration = 0.1f;
    private float attackAnimationTimer = 0f;
    [SerializeField]
    private Transform projectileSpawnPoint;

    private void Awake()
    {
        weaponSpriteRenderer = weaponHoldPoint.GetComponent<SpriteRenderer>();
        weaponAnimator = weaponHoldPoint.GetComponent<Animator>();
    }

    void Update()
    {

        //Prevents attacking while the game is paused
        if (Time.timeScale == 0f)
        {
            return;
        }

        //Handles the weapon attack cooldown
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
        }

        //Handles the attack animation duration
        if (attackAnimationTimer > 0f)
        {
            attackAnimationTimer -= Time.deltaTime;
        }

        //Checks for attack input
        if (Input.GetMouseButtonDown(0))
        {
            attack();
        }
    }

    //This will be called when switching a weapon in the hotbar
    public void equipWeapon(string weaponName)
    {
        foreach (WeaponSettings weapon in weapons)
        {
            if (weapon.weaponName == weaponName)
            {
                //Weapon sprite is added to played when correlating hotbar slot is clicked
                currentWeapon = weapon;
                weaponSpriteRenderer.sprite = currentWeapon.weaponSprite;

                Debug.Log("Equipped: " + currentWeapon.weaponName);
                return;
            }
        }

        Debug.LogWarning("Weapon not found: " + weaponName);
    }

    public Sprite getWeaponIcon(string weaponName)
    {
        foreach (WeaponSettings weapon in weapons)
        {
            if (weapon.weaponName == weaponName)
            {
                return weapon.weaponIcon;
            }
        }

        return null;
    }

    //For testing purposes only
    //Unequips current weapon
    public void unequipWeapon()
    {
        currentWeapon = null;
        weaponSpriteRenderer.sprite = null;
    }

    private void attack()
    {
        //Prevents attacking without a weapon
        if (currentWeapon == null)
        {
            return;
        }

        //Prevents attacking during cooldown or an existing attack
        if (attackTimer > 0f || attackAnimationTimer > 0f)
        {
            return;
        }

        //Displays the weapon attack information
        Debug.Log("Attacking with: " + currentWeapon.weaponName);

        float damage = currentWeapon.damage;

        //Starts the attack animation
        weaponAnimator.SetTrigger("attack");
        attackAnimationTimer = attackAnimationDuration;

        //Plays the equipped weapon's attack sound
        if (currentWeapon.attackSound != null)
        {
            GameSoundEffects.playSound(currentWeapon.attackSound, transform.position);
        }

        //Check if the player has a damage boost
        PlayerController playerController = GetComponent<PlayerController>();

        if (playerController != null && playerController.isDamageBoosted)
        {
            damage *= playerController.damageBoostMultiplier;
            Debug.Log("Damage Boost Active!");
        }

        Debug.Log("Damage: " + damage);
        Debug.Log("Attack Range: " + currentWeapon.attackRange);

        //Determines the attack based on weapon type
        switch (currentWeapon.weaponType)
        {
            case WeaponType.Melee:
                meleeAttack(damage);
                break;

            case WeaponType.Stun:stunAttack();
                break;

            case WeaponType.Ranged:rangedAttack(damage);
                break;
        }

        //Sets the cooldown based on the equipped weapon
        attackTimer = currentWeapon.hitRate;
    }

    private void meleeAttack(float damage)
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(weaponHoldPoint.position, currentWeapon.attackRange);

        HashSet<EnemyController> damagedEnemies = new HashSet<EnemyController>();

        foreach (Collider2D enemy in hitEnemies)
        {
            if (enemy.isTrigger)
            {
                continue;
            }

            EnemyController enemyController = enemy.GetComponentInParent<EnemyController>();

            if (enemyController != null && !damagedEnemies.Contains(enemyController))
            {
                damagedEnemies.Add(enemyController);
                Debug.Log("Hit enemy!");
                enemyController.takeDamage(damage);
            }
        }
    }

    private void stunAttack()
    {
        //Creates the dust cloud
        if (currentWeapon.stunEffectPrefab != null)
        {
            GameObject dustCloud = Instantiate(currentWeapon.stunEffectPrefab, weaponHoldPoint.position, Quaternion.identity);
            dustCloud.transform.right = transform.right;
            Destroy(dustCloud, currentWeapon.stunEffectDuration);
        }

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(weaponHoldPoint.position, currentWeapon.attackRange);

        HashSet<EnemyController> stunnedEnemies = new HashSet<EnemyController>();

        foreach (Collider2D enemy in hitEnemies)
        {
            if (enemy.isTrigger)
            {
                continue;
            }

            EnemyController enemyController = enemy.GetComponentInParent<EnemyController>();

            if (enemyController != null && !stunnedEnemies.Contains(enemyController))
            {
                stunnedEnemies.Add(enemyController);
                enemyController.stunEnemy(currentWeapon.stunDuration);
            }
        }
    }

    private void rangedAttack(float damage)
    {
        if (currentWeapon.projectilePrefab == null || projectileSpawnPoint == null)
        {
            Debug.LogWarning("Projectile is not configured!");
            return;
        }

        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 direction = (mousePosition - (Vector2)projectileSpawnPoint.position).normalized;

        //Creates the projectile
        GameObject projectile = Instantiate(currentWeapon.projectilePrefab,projectileSpawnPoint.position,Quaternion.identity);

        ProjectileController projectileController = projectile.GetComponent<ProjectileController>();

        if (projectileController != null)
        {
            projectileController.initialize(direction, damage, currentWeapon.projectileSpeed, currentWeapon.attackRange);
        }
        else
        {
            Destroy(projectile);
        }
    }
}
