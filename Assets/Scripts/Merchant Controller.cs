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


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");
        playerController = player.GetComponent<PlayerController>();
        collect = GetComponent<CollectableController>();
        invent = player.GetComponent<InventoryManager>();
    }

    // Update is called once per frame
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
        Debug.Log("Shop Opened");
        shopPanel.SetActive(true);
    }

    public void closeShop()
    {
        shopPanel.SetActive(false);
    }

    public void buyPotion()
    {
        if (playerController.gold >= 10)
        {
            playerController.subtractGold(10);
            //playerController.addHealthPotion();
            invent.addItem(items[0].itemName, items[0].itemSprite, items[0].itemType);
            Debug.Log("Potion purchased");
        }
    }

}
