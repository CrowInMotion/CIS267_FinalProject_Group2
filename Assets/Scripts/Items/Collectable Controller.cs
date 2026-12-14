using UnityEngine;

public class CollectableController : MonoBehaviour
{
    //Start is called once before the first execution of Update after the MonoBehaviour is created

    private GameObject player;
    private PlayerController playerController;
    private InventoryManager invent;
    private Rigidbody2D rb;
    public float speedBoostDuration = 5f;
    public float damageBoostDuration = 5f;
    [System.Serializable]
    public class itemSettings
    {
        public string itemName;
        public Sprite itemSprite;
        public Sprite itemIcon;
    }
    [SerializeField]
    private itemSettings[] items;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");
        playerController = player.GetComponent<PlayerController>();
        invent = player.GetComponent<InventoryManager>();
    }

    //Update is called once per frame
    void Update()
    {
        
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        if (gameObject.CompareTag("Healing"))
        {
            playerController.heal(1);
            Destroy(gameObject);
        }

        else if (gameObject.CompareTag("Gold"))
        {
            playerController.addGold(1);
            Destroy(gameObject);
        }

        else if (gameObject.CompareTag("Potion"))
        {
            invent.addItem(items[0].itemName, items[0].itemSprite, InventoryManager.ItemType.Consumable);
            Destroy(gameObject);
        }

        else if (gameObject.CompareTag("SpeedBoost"))
        {
            playerController.speedBoost(speedBoostDuration);
            Destroy(gameObject);
        }

        else if (gameObject.CompareTag("DamageBoost"))
        {
            playerController.damageBoost(damageBoostDuration);
            Destroy(gameObject);
        }
        else if (gameObject.CompareTag("Armor"))
        {
            //Keep the pickup if the player's armor is already full
            if (playerController.addArmor(1))
            {
                Destroy(gameObject);
            }
        }
    }
}
