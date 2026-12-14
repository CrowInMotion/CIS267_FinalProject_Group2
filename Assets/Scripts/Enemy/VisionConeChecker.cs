using UnityEngine;

public class VisionConeChecker : MonoBehaviour
{
    public Color detectedColor = Color.red;
    public Color undetectedColor = Color.yellow;
    public Color searchingColor = Color.orange;

    private EnemyController enemyControllerScript;
    private SpriteRenderer spriteRenderer;

    //Attached to VisionCone as a child of the VisionPivot and Enemy
    private void Start()
    {
        enemyControllerScript = GetComponentInParent<EnemyController>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        updateVisionColor();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        checkPlayerVisibility(collision);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        checkPlayerVisibility(collision);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //Debug.Log("Player exited the vision cone");
            enemyControllerScript.setVisionConeDetection(false);
        }
    }

    //Checks if the collision object is the player
    //If it is the player, checks if the player is visible by calling isPlayerVisible
    private void checkPlayerVisibility(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController playerControllerScript = collision.GetComponent<PlayerController>();

            if (playerControllerScript != null)
            {
                bool detected;

                //Prevents detection while the player is invisible
                if (playerControllerScript.isPlayerInvisible())
                {
                    detected = false;
                }

                //Checks if a wall is obstructing vision
                else if (!enemyControllerScript.hasLineOfSight(collision.transform.position))
                {
                    detected = false;
                }

                //Checks player visibility and enemy awareness
                else if (playerControllerScript.isPlayerVisible() ||enemyControllerScript.getIsPlayerDetected() || enemyControllerScript.getIsSearchingForPlayer())
                {
                    detected = true;
                }
                else
                {
                    detected = false;
                }

                enemyControllerScript.setVisionConeDetection(detected);
            }
        }
    }

    //Updates the vision cone color based on the enemy's awareness
    private void updateVisionColor()
    {
        if (enemyControllerScript.getIsPlayerDetected())
        {
            spriteRenderer.color = detectedColor;
        }

        else if (enemyControllerScript.getIsSearchingForPlayer())
        {
            spriteRenderer.color = searchingColor;
        }

        else
        {
            spriteRenderer.color = undetectedColor;
        }
    }
}