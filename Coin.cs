using UnityEngine;

public class Coin : MonoBehaviour
{

    public float moveSpeed = 3f;
    void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
           

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(1);
            }

            // Wait for sound to play before destroying
            Destroy(gameObject, 0.1f);  // Destroy after 0.1 seconds
        }
    }



}