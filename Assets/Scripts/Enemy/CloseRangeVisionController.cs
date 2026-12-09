using UnityEngine;

public class CloseRangeVisionController : MonoBehaviour
{
    private EnemyController enemyControllerScript;

    //Attached to CloseRangeVision as a child of the VisionPoint and Enemy
    void Start()
    {
        enemyControllerScript = GetComponentInParent<EnemyController>();
    }


    //Close range vision is always active, so no need to check if the player is visible
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //Debug.Log("Player entered close-range vision");
            enemyControllerScript.setCloseRangeDetection(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //Debug.Log("Player exited close-range vision");
            enemyControllerScript.setCloseRangeDetection(false);
        }
    }
}