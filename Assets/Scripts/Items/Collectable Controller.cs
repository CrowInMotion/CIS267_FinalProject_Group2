using UnityEngine;

public class CollectableController : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        PlayerController playerController = collision.GetComponent<PlayerController>();
        InventoryManager invent = collision.GetComponent<InventoryManager>();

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
            //Retrieves the item's name and sprite from the GameObject
            string itemName = gameObject.name.Replace("(Clone)", "").Trim();
            Sprite itemSprite = GetComponent<SpriteRenderer>().sprite;

            //Keeps the pickup if the inventory is full
            if (invent.addItem(itemName, itemSprite,InventoryManager.ItemType.Consumable))
            {
                invent.playPotionPickupSound();
                Destroy(gameObject);
            }
        }

        else if (gameObject.CompareTag("SpeedBoost"))
        {
            playerController.speedBoost();
            Destroy(gameObject);
        }

        else if (gameObject.CompareTag("DamageBoost"))
        {
            playerController.damageBoost();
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