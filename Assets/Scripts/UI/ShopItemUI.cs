using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItemUI : MonoBehaviour
{
    [Header("Item References")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemName;
    [SerializeField] private TMP_Text itemPrice;
    [SerializeField] private Button buyButton;

    public void setupItem(MerchantController.itemSettings item, int index, MerchantController merchant)
    {
        //Assigns the item's visual information
        itemIcon.sprite = item.itemIcon;

        if (itemIcon.sprite == null)
        {
            itemIcon.sprite = item.itemSprite;
        }

        itemName.text = item.itemName;
        itemPrice.text = item.buyPrice + "gp";

        //Assigns the purchasing function
        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(() => merchant.buyItem(index));
    }
}