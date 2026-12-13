using UnityEngine;
using System.Collections.Generic;

public class WeaponManager : MonoBehaviour
{
    [System.Serializable]
    public class WeaponSettings
    {
        public string weaponName;
        public Sprite weaponSprite;
        public Sprite weaponIcon;
        public float hitRate;
        public float damage;
        public float attackRange;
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

        //Check if the player has a damage boost
        PlayerController playerController = GetComponent<PlayerController>();

        if (playerController != null && playerController.isDamageBoosted)
        {
            damage *= playerController.damageBoostMultiplier;
            Debug.Log("Damage Boost Active!");
        }

        Debug.Log("Damage: " + damage);
        Debug.Log("Attack Range: " + currentWeapon.attackRange);

        //Find enemies within weapon range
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

        //Sets the cooldown based on the equipped weapon
        attackTimer = currentWeapon.hitRate;
    }
}
