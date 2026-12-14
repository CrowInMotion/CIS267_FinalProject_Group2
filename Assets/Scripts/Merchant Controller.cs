using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MerchantController : MonoBehaviour
{
    private GameObject player;
    private PlayerController playerController;
    private bool playerNear = false;

    [SerializeField]
    private GameObject shopUI;

    private InventoryManager invent;

    [Header("Interaction UI")]
    [SerializeField] 
    private GameObject interactionPrompt;

    [Header("Shop Item UI")]
    [SerializeField] 
    private Transform shopItemContainer;
    [SerializeField] 
    private GameObject shopItemPrefab;

    [Header("Shopkeep Dialogue")]
    [SerializeField] 
    private TMP_Text shopkeepDialogue;

    [Header("Selling UI")]
    [SerializeField]
    private Button sellButton;

    [SerializeField]
    private TMP_Text sellPriceText;

    [SerializeField]
    [Range(0f, 1f)]
    private float sellPriceMultiplier = 0.5f;


    [System.Serializable]
    public class itemSettings
    {
        public string itemName;
        public Sprite itemSprite;
        public Sprite itemIcon;
        public InventoryManager.ItemType itemType;
        public int buyPrice;
    }

    [SerializeField]
    private itemSettings[] items;

    void Start()
    {
        interactionPrompt.SetActive(false);
        shopUI.SetActive(false);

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

        generateShopItems();
    }

    void Update()
    {
        //Opens or closes the shop when interacting
        if (playerNear && Input.GetKeyDown(KeyCode.E))
        {
            if (shopUI.activeSelf)
            {
                closeShop();
            }
            else if (Time.timeScale != 0f)
            {
                openShop();
            }
        }

        //Updates the selling price while the shop is open
        if (shopUI.activeSelf)
        {
            updateSellPrice();
        }

        //Updates the interaction prompt
        updateInteractionPrompt();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerNear = true;
            Debug.Log("Player entered radius");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerNear = false;
            Debug.Log("Player exited radius");
        }
    }

    private void updateInteractionPrompt()
    {
        interactionPrompt.SetActive(playerNear && !shopUI.activeSelf);
    }

    private void openShop()
    {
        shopUI.SetActive(true);
        Time.timeScale = 0f;

        updateDialogue("Come to browse my wares?");
        updateSellPrice();

        Debug.Log("Shop Opened");
    }

    public void closeShop()
    {
        shopUI.SetActive(false);
        Time.timeScale = 1f;

        Debug.Log("Shop Closed");
    }

    private void generateShopItems()
    {
        //Creates a UI object for each item sold by the merchant
        for (int i = 0; i < items.Length; i++)
        {
            GameObject newItem = Instantiate(
                shopItemPrefab, shopItemContainer);

            ShopItemUI itemUI = newItem.GetComponent<ShopItemUI>();

            itemUI.setupItem(items[i], i, this);
        }
    }

    //Purchases an item based on its position in the items array
    public void buyItem(int index)
    {
        if (items == null || index < 0 ||
            index >= items.Length || items[index] == null)
        {
            Debug.LogError("Merchant item is not configured!");
            return;
        }

        itemSettings item = items[index];

        if (playerController.gold < item.buyPrice)
        {
            Debug.Log("Not enough gold!");
            updateDialogue("You don't have enough gold!");
            return;
        }

        //Immediately applies upgrades without using inventory space
        if (item.itemType == InventoryManager.ItemType.Upgrade)
        {
            if (applyUpgrade(item.itemName))
            {
                playerController.subtractGold(item.buyPrice);
                Debug.Log(item.itemName + " purchased successfully!");
            }

            return;
        }

        //Adds regular items to the inventory
        if (invent.addItem(item.itemName, item.itemSprite, item.itemType))
        {
            updateDialogue("A fine choice!");
            playerController.subtractGold(item.buyPrice);
            Debug.Log(item.itemName + " purchased successfully!");

            updateSellPrice();
        }
        else
        {
            updateDialogue("You've got no room for that!");
            Debug.Log("Inventory is full!");
        }
    }

    //Finds the merchant's settings for the selected inventory item
    private itemSettings getSelectedItemSettings()
    {
        InventoryManager.InventorySlot selectedItem = invent.getSelectedItem();

        //Checks if the selected slot is empty
        if (selectedItem == null ||
            string.IsNullOrEmpty(selectedItem.itemName))
        {
            return null;
        }

        if (items == null)
        {
            return null;
        }

        //Finds the corresponding item in the merchant's array
        foreach (itemSettings item in items)
        {
            if (item != null &&
                item.itemName == selectedItem.itemName)
            {
                return item;
            }
        }

        return null;
    }
    
    //Calculate the sell price based on buyprice
    private int calculateSellPrice(itemSettings item)
    {
        return Mathf.FloorToInt(item.buyPrice * sellPriceMultiplier);
    }

    //Updates the displayed selling price and button availability
    private void updateSellPrice()
    {
        itemSettings item = getSelectedItemSettings();

        if (item == null || calculateSellPrice(item) <= 0)
        {
            sellPriceText.text = "0gp";
            sellButton.interactable = false;
        }
        else
        {
            sellPriceText.text = calculateSellPrice(item) + "gp";
            sellButton.interactable = true;
        }
    }

    //Sells the currently selected inventory item
    public void sellItem()
    {
        itemSettings item = getSelectedItemSettings();

        if (item == null)
        {
            return;
        }

        int sellPrice = calculateSellPrice(item);

        if (sellPrice <= 0)
        {
            return;
        }

        int slot = invent.getSelectedSlot();

        //Removes the item and awards gold to the player
        invent.removeItem(slot);
        playerController.addGold(sellPrice);

        Debug.Log("Sold " + item.itemName + " for " + sellPrice + " gold!");

        updateSellPrice();
    }

    private bool applyUpgrade(string itemName)
    {
        switch (itemName)
        {
            case "Permanent Health":

                playerController.maxHealth += 1;
                playerController.heal(1);

                updateDialogue("Feeling stronger already?");
                Debug.Log("Maximum health increased!");
                return true;

            case "Temporary Armor":
                if (playerController.addArmor(1))
                {
                    updateDialogue("A little protection never hurts!");
                    return true;
                }
                else
                {
                    updateDialogue("You've got enough protection for now!");
                    return false;
                }

            default:

                Debug.LogWarning("Upgrade not recognized!");
                return false;
        }
    }
    private void updateDialogue(string dialogue)
    {
        shopkeepDialogue.text = "Shopkeep: " + dialogue;
    }

}