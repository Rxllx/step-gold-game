using UnityEngine;

public class Player : MonoBehaviour
{
    public Rigidbody2D rb;

    public float moveSpeed ;
    public float jumpForce = 8f;
    public float gravityScale = 2f;

    public AudioClip jumpSound;  // Add jump sound here
    public AudioClip coinSound;  // Add coin sound here
    private AudioSource playerAudio;  // One audio source for all sounds

    private bool isGrounded;

    public GameManager gameManager;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityScale;

        // Add audio source via code
        playerAudio = gameObject.AddComponent<AudioSource>();
        playerAudio.playOnAwake = false;
    }

    void Update()
    {
        // Auto-move to the right
        rb.linearVelocity = new Vector2(moveSpeed, rb.linearVelocity.y);

        // Jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            // Play jump sound
            if (jumpSound != null)
            {
                playerAudio.PlayOneShot(jumpSound);
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (rb.linearVelocity.y < 0)
            {
                collision.gameObject.GetComponent<Enemy>().Die();
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
            else
            {
                Die();
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            // Play coin sound
            if (coinSound != null)
            {
                playerAudio.PlayOneShot(coinSound);
            }

            Destroy(other.gameObject);
        }
    }

    void Die()
    {
        gameManager.GameOver();
        gameObject.SetActive(false);
    }
}
