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


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");
        playerController = player.GetComponent<PlayerController>();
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
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            playerNear = false;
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
            playerController.addHealthPotion();
            Debug.Log("Potion purchased");
        }
    }

}
