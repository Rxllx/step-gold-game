using UnityEngine;

public class Background_mov : MonoBehaviour
{
    public float speed = 2f;
    private float width;

    void Start()
    {
        // Get width of the sprite
        width = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void Update()
    {
        // Move left
        transform.Translate(Vector2.left * speed * Time.deltaTime);

        // If background goes off screen, move it to the right
        if (transform.position.x <= -width)
        {
            transform.position += new Vector3(width * 2f, 0, 0);
        }
    }
}

