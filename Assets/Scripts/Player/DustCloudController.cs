using UnityEngine;

public class DustCloudController : MonoBehaviour
{
    [Header("Dust Cloud Settings")]
    public float moveSpeed = 2f;
    public float expansionSpeed = 0.5f;
    public float fadeSpeed = 3f;

    private SpriteRenderer[] dustSprites;

    void Start()
    {
        //Gets all sprites within the dust cloud
        dustSprites = GetComponentsInChildren<SpriteRenderer>();
    }

    void Update()
    {
        //Moves the dust cloud forward
        transform.position += transform.right * moveSpeed * Time.deltaTime;

        //Gradually expands the dust cloud
        transform.localScale += new Vector3(expansionSpeed, expansionSpeed, 0f) * Time.deltaTime;

        //Gradually fades each dust sprite
        foreach (SpriteRenderer dustSprite in dustSprites)
        {
            Color color = dustSprite.color;

            color.a = Mathf.Max(0f, color.a - fadeSpeed * Time.deltaTime);

            dustSprite.color = color;
        }
    }
}