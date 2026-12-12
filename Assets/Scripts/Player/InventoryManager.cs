using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    //Item categories that can be equipped in the hotbar
    public enum ItemType
    {
        Weapon,
        Utility,
        Consumable
    }

    [System.Serializable]
    public class InventorySlot
    {
        public string itemName;
        public Sprite itemSprite;
        public ItemType itemType;
    }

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

    //Hotbar color varaibles
    [SerializeField] 
    private Color selectedColor = Color.white;
    [SerializeField] 
    private Color unselectedColor = Color.gray;

    //Slot 0 is always selected first
    private int selectedSlot = 0;

    void Start()
    {
        updateSlotSelection();
    }

    void Update()
    {
        checkSlotSelection();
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



    private void selectSlot(int slot)
    {
        selectedSlot = slot;

        updateSlotSelection();

        //Testing each slot
        Debug.Log("Selected Slot: " + (selectedSlot + 1));
    }


    //Selected and unselected slots are updated with the colors set in inspector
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
        hotbar[slot] = new InventorySlot();
    }
}