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
    Animator animator;

    private float attackTimer = 0f;

    private void Awake()
    {
        weaponSpriteRenderer = weaponHoldPoint.GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        //Prevents attacking while the game is paused
        if (Time.timeScale == 0f)
        {
            return;
        }

        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;

            //Stops the attack animation once the timer expires
            if (attackTimer <= 0f)
            {
                animator.SetBool("isAttacking", false);
            }
        }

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

        //Prevents attacking during cooldown
        if (attackTimer > 0f)
        {
            return;
        }

        //Displays the weapon attack information
        Debug.Log("Attacking with: " + currentWeapon.weaponName);

        float damage = currentWeapon.damage;
        animator.SetBool("isAttacking", true);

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
