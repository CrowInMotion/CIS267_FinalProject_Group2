using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [System.Serializable]
    public class WeaponSettings
    {
        public string weaponName;
        public Sprite weaponSprite;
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

    private float attackTimer = 0f;


    void Start()
    {
        weaponSpriteRenderer = weaponHoldPoint.GetComponent<SpriteRenderer>();

        equipWeapon("Dagger");
    }

    void Update()
    {
        //This is for testing weapon changes
        //KeyCode.Alpha0 through KeyCode.Alpha9 represent the number keys at the top of the keyboard 
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            equipWeapon("Dagger");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            equipWeapon("Club");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            equipWeapon("Dirt Jar");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            equipWeapon("Slingshot");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            equipWeapon("Sword");
        }

        //For testing purposes only
        //Pressing 0 will unequip the weapon
        //Not needed on full release, dagge will be default
        else if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            unequipWeapon();
        }

        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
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

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyController enemyController = enemy.GetComponentInParent<EnemyController>();

            if (enemyController != null)
            {
                Debug.Log("Hit enemy!");
                enemyController.takeDamage(damage);
            }
        }

        //Sets the cooldown based on the equipped weapon
        attackTimer = currentWeapon.hitRate;
    }
}
