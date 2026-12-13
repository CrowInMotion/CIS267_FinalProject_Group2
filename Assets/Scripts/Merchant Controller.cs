using Unity.VisualScripting;
using UnityEngine;

public class MerchantController : MonoBehaviour
{

    private GameObject player;
    private PlayerController playerController;
    private Rigidbody2D rb;
    private bool playerNear = false;
    [SerializeField]
    private GameObject shopPanel;
    private CollectableController collect;
    private InventoryManager invent;

    [System.Serializable]
    public class itemSettings
    {
        public string itemName;
        public Sprite itemSprite;
        public Sprite itemIcon;
        public InventoryManager.ItemType itemType;
    }
    [SerializeField]
    private itemSettings[] items;


    //Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogError("Merchant could not find the Player!");
            return;
        }

        playerController = player.GetComponent<PlayerController>();
        invent = player.GetComponent<InventoryManager>();

        if (playerController == null || invent == null)
        {
            Debug.LogError("Player is missing PlayerController or InventoryManager!");
            return;
        }

        collect = GetComponent<CollectableController>();
    }

    //Update is called once per frame
    void Update()
    {
        if(playerNear && Input.GetKeyDown(KeyCode.E))
        {
            openShop();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            playerNear = true;
            Debug.Log("Player entered radius");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            playerNear = false;
            Debug.Log("Player exited radius");
        }
    }

    private void openShop()
    {
        if (shopPanel == null)
        {
            Debug.LogError("Merchant shop panel is not assigned!");
            return;
        }

        Debug.Log("Shop Opened");
        shopPanel.SetActive(true);
    }

    public void closeShop()
    {
        shopPanel.SetActive(false);
    }

    public void buyPotion()
    {
        if (items == null || items.Length == 0 || items[0] == null)
        {
            Debug.LogError("Merchant potion item is not configured!");
            return;
        }

        if (playerController.gold < 10)
        {
            Debug.Log("Not enough gold to buy a potion!");
            return;
        }

        if (invent.addItem(items[0].itemName, items[0].itemSprite, items[0].itemType))
        {
            playerController.subtractGold(10);
            Debug.Log("Potion purchased successfully!");
        }
        else
        {
            Debug.Log("Inventory is full!");
        }
    }
}
