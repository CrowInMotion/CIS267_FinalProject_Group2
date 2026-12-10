using UnityEngine;

public class CollectableController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private GameObject player;
    private PlayerController playerController;
    private Rigidbody2D rb;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");
        playerController = player.GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (gameObject.CompareTag("Healing") && collision.gameObject.CompareTag("Player"))
        {
            playerController.heal(1);
            Destroy(this.gameObject);
        }

        if(gameObject.CompareTag("Gold") && collision.gameObject.CompareTag("Player"))
        {
            playerController.addGold(1);
            Destroy(this.gameObject);
        }

        if(gameObject.CompareTag("Potion") && collision.gameObject.CompareTag("Player"))
        {
            playerController.addHealthPotion();
            Destroy(this.gameObject);
        }
    }
}
