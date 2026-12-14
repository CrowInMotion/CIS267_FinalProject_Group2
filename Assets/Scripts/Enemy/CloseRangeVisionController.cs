using UnityEngine;

public class CloseRangeVisionController : MonoBehaviour
{
    private EnemyController enemyControllerScript;

    void Start()
    {
        enemyControllerScript = GetComponentInParent<EnemyController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        checkPlayerDetection(collision);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        checkPlayerDetection(collision);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            enemyControllerScript.setCloseRangeDetection(false);
        }
    }

    private void checkPlayerDetection(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController player = collision.GetComponent<PlayerController>();

            //Prevents detection while the player is invisible
            if (player.isPlayerInvisible())
            {
                enemyControllerScript.setCloseRangeDetection(false);
                return;
            }

            //Checks if the enemy has a clear line of sight to the player
            enemyControllerScript.setCloseRangeDetection(enemyControllerScript.hasLineOfSight(collision.transform.position));
        }
    }
}