using UnityEngine;

public class Ground_movement : MonoBehaviour
{
    public float speed = 2f;
    public float groundWidth = 10f;  // Width of your ground sprite

    private bool gameStarted = false;
    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        if (gameStarted)
        {
            transform.Translate(Vector2.left * speed * Time.deltaTime);

            // Loop back when off-screen
            if (transform.position.x <= startPosition.x - groundWidth)
            {
                transform.position = new Vector3(
                    startPosition.x + groundWidth,
                    transform.position.y,
                    transform.position.z
                );
            }
        }
    }

    public void StartGame()
    {
        gameStarted = true;
    }
}
