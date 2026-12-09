using UnityEngine;

public class PlayerController : MonoBehaviour
{

    [Header("Movement Settings")]
    public float moveSpeed;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 moveVelocity;

    private bool isVisible;

    //Attached to player
    //Handles physics to move player up, down, left, and right
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        isVisible = false;
    }

    //Get player movement here
    //We will use update to get user input
    void Update()
    {
        //Get input from the user
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        //flipSprite(moveX);

        moveInput = new Vector2(moveX, moveY).normalized;
        moveVelocity = moveInput * moveSpeed;
    }


    //Performs physics here
    private void FixedUpdate()
    {
        //Apply the physics to the player
        rb.linearVelocity = moveVelocity;
    }

    private void flipSprite(float moveX)
    {
        //MoveX will be positive or negative depending on if the players moves left or right
        if (moveX > 0)
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
        else if (moveX < 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
    }

    public bool isPlayerVisible()
    {
        return isVisible;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Light"))
        {
            Debug.Log("Player entered torchlight");
            isVisible = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Light"))
        {
            Debug.Log("Player exited torchlight");
            isVisible = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

    }

    private void OnCollisionExit2D(Collision2D collision)
    {

    }

}
