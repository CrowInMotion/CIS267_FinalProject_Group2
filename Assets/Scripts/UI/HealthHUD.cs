using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class HealthHUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Transform heartContainer;
    [SerializeField] private GameObject heartPrefab;

    [Header("Heart Colors")]
    [SerializeField] private Color fullHeartColor = Color.red;
    [SerializeField] private Color emptyHeartColor = Color.gray;
    [SerializeField] private Color armorHeartColor = Color.cyan;

    private List<Image> hearts = new List<Image>();

    private int previousHealth = -1;
    private int previousMaxHealth = -1;
    private int previousArmor = -1;

    void Start()
    {
        updateHealthHUD();
    }

    void Update()
    {
        //Only updates the HUD when health or armor changes
        if (previousHealth != playerController.currentHealth ||
            previousMaxHealth != playerController.maxHealth ||
            previousArmor != playerController.currentArmor)
        {
            updateHealthHUD();
        }
    }

    private void updateHealthHUD()
    {
        int totalHearts = playerController.maxHealth +
                          playerController.currentArmor;

        //Creates additional hearts when needed
        while (hearts.Count < totalHearts)
        {
            GameObject newHeart = Instantiate(heartPrefab, heartContainer);
            hearts.Add(newHeart.GetComponent<Image>());
        }

        //Removes unnecessary hearts
        while (hearts.Count > totalHearts)
        {
            int lastHeart = hearts.Count - 1;

            Destroy(hearts[lastHeart].gameObject);
            hearts.RemoveAt(lastHeart);
        }

        //Updates the color of each heart
        for (int i = 0; i < hearts.Count; i++)
        {
            if (i < playerController.currentHealth)
            {
                hearts[i].color = fullHeartColor;
            }
            else if (i < playerController.maxHealth)
            {
                hearts[i].color = emptyHeartColor;
            }
            else
            {
                hearts[i].color = armorHeartColor;
            }
        }

        //Stores the current values for comparison
        previousHealth = playerController.currentHealth;
        previousMaxHealth = playerController.maxHealth;
        previousArmor = playerController.currentArmor;
    }
}