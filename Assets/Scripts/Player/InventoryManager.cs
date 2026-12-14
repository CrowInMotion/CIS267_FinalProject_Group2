using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    private PlayerController player;
    
    //Item categories
    public enum ItemType
    {
        Weapon,
        Utility,
        Consumable,
        Upgrade
    }

    [System.Serializable]
    public class InventorySlot
    {
        public string itemName;
        public Sprite itemSprite;
        public ItemType itemType;
    }

    [Header("Sound Effects")]
    [SerializeField]
    private AudioClip potionPickupSound;
    [SerializeField] private AudioClip drinkPotionSound;

    //Variables for the hotbar
    [SerializeField] 
    private InventorySlot[] hotbar = new InventorySlot[5];
    [SerializeField] 
    private Image[] slotBackgrounds = new Image[5];
    [SerializeField] 
    private Image[] slotIcons = new Image[5];
    [SerializeField] 
    private Sprite selectedSlotSprite;
    [SerializeField] 
    private Sprite unselectedSlotSprite;

    //Slot 0 is always selected first
    private int selectedSlot = 0;

    private WeaponManager weaponManagerScript;

    void Start()
    {
        weaponManagerScript = GetComponent<WeaponManager>();

        updateSlotSelection();
        updateSlotIcons();

        //Adds and equips the player's starting weapon
        addItem("Dagger", weaponManagerScript.getWeaponIcon("Dagger"), ItemType.Weapon);

        player = GetComponent<PlayerController>();
    }

    void Update()
    {
        checkSlotSelection();
        useItems();
    }

    private void checkSlotSelection()
    {
        //KeyCode.Alpha1 through KeyCode.Alpha5 represent the number keys at the top of the keyboard
        //These keys correlate to the five inventory slots on the hot bar
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            selectSlot(0);
        }    


        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            selectSlot(1);
        }
            

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            selectSlot(2);
        }


        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            selectSlot(3);
        }


        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            selectSlot(4);
        }

    }

    //Selected and unselected slots are updated with the colors set in inspector
    private void selectSlot(int slot)
    {
        selectedSlot = slot;

        updateSlotSelection();
        equipSelectedItem();

        Debug.Log("Selected Slot: " + (selectedSlot + 1));
    }

    //Updates the hotbar sprites based on the selected slot
    private void updateSlotSelection()
    {
        for (int i = 0; i < slotBackgrounds.Length; i++)
        {
            if (i == selectedSlot)
            {
                slotBackgrounds[i].sprite = selectedSlotSprite;
            }
            else
            {
                slotBackgrounds[i].sprite = unselectedSlotSprite;
            }
        }
    }

    private void equipSelectedItem()
    {
        InventorySlot item = hotbar[selectedSlot];

        //Checks if the selected slot is empty
        if (item == null || string.IsNullOrEmpty(item.itemName))
        {
            weaponManagerScript.unequipWeapon();
            return;
        }

        //Checks if the selected item is a weapon
        if (item.itemType == ItemType.Weapon)
        {
            weaponManagerScript.equipWeapon(item.itemName);
        }
        else
        {
            weaponManagerScript.unequipWeapon();
        }
    }

    //Updates the item icons displayed in the hotbar
    private void updateSlotIcons()
    {
        for (int i = 0; i < hotbar.Length; i++)
        {
            if (hotbar[i] != null &&
                !string.IsNullOrEmpty(hotbar[i].itemName))
            {
                slotIcons[i].sprite = hotbar[i].itemSprite;
                slotIcons[i].enabled = true;
            }
            else
            {
                slotIcons[i].sprite = null;
                slotIcons[i].enabled = false;
            }
        }
    }

    //Called to add an item to inventory through pickup or purchase
    public bool addItem(string itemName, Sprite itemSprite, ItemType itemType)
    {
        for (int i = 0; i < hotbar.Length; i++)
        {
            //Finds an empty space in the hotbar to add the item
            if (hotbar[i] == null || string.IsNullOrEmpty(hotbar[i].itemName))
            {
                hotbar[i] = new InventorySlot();

                hotbar[i].itemName = itemName;
                hotbar[i].itemSprite = itemSprite;
                hotbar[i].itemType = itemType;

                updateSlotIcons();

                //Equips the item if it was added to the selected slot
                if (i == selectedSlot)
                {
                    equipSelectedItem();
                }

                //Return true is the item was added successfully
                return true;
            }
        }

        //Return false if there are no empty spaces in the inventory
        Debug.Log("Inventory is full");
        return false;
    }

    //Called when trying to remove an item through selling (maybe destroying or dropping?)
    public void removeItem(int slot)
    {
        if (slot < 0 || slot >= hotbar.Length)
        {
            Debug.Log("Invalid inventory slot");
            return;
        }

        hotbar[slot] = new InventorySlot();

        updateSlotIcons();

        if (slot == selectedSlot)
        {
            equipSelectedItem();
        }
    }

    //Returns the currently selected hotbar slot
    public int getSelectedSlot()
    {
        return selectedSlot;
    }

    //Returns the item in the currently selected hotbar slot
    public InventorySlot getSelectedItem()
    {
        return hotbar[selectedSlot];
    }

    public void useItems()
    {
        //Prevents items from being used while the game is paused
        if (Time.timeScale == 0f)
        {
            return;
        }

        InventorySlot item = getSelectedItem();

        //Checks if the selected inventory slot is empty
        if (item == null || string.IsNullOrEmpty(item.itemName))
        {
            return;
        }

        //Checks if the selected item is consumable and the mouse is clicked
        if (item.itemType == ItemType.Consumable && Input.GetMouseButtonDown(0))
        {
            if (item.itemName == "Health Potion")
            {
                player.heal(2);
            }
            else if (item.itemName == "Speed Potion")
            {
                player.speedBoost();
            }
            else if (item.itemName == "Potion of Invisibility")
            {
                player.useInvisibilityPotion();
            }
            else
            {
                //Prevents unrecognized consumables from being removed
                return;
            }

            //Plays the potion drinking sound
            GameSoundEffects.playSound(drinkPotionSound, transform.position);

            //Removes the consumed potion
            removeItem(selectedSlot);
        }
    }

    public void playPotionPickupSound()
    {
        if (potionPickupSound != null)
        {
            GameSoundEffects.playSound(potionPickupSound, transform.position);
        }
    }
}