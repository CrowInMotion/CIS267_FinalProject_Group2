using UnityEngine;

public class VisionConeChecker : MonoBehaviour
{

    private EnemyController enemyControllerScript;

    private void Start()
    {
        enemyControllerScript = GetComponentInParent<EnemyController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player entered vision cone");
            enemyControllerScript.playerDetected();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player entered vision cone");
            enemyControllerScript.playerDetected();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        Debug.Log("Player exited the vision cone");
        enemyControllerScript.playerLost();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Debug.Log("Player exited the vision cone");
        enemyControllerScript.playerLost();
    }
}
