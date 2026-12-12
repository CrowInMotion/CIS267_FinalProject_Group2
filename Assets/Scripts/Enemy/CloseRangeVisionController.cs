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
            enemyControllerScript.setCloseRangeDetection(enemyControllerScript.hasLineOfSight(collision.transform.position));
        }
    }
}