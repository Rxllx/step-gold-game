using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 3f;
    public GameObject coinPrefab;

    void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;
    }

    public void Die()
    {
        Debug.Log("Enemy Die() called!");
        Debug.Log("Coin Prefab: " + coinPrefab);

        if (coinPrefab != null)
        {
            Debug.Log("Spawning coin at: " + transform.position);
            Instantiate(coinPrefab, transform.position, Quaternion.identity);
        }
        else
        {
            Debug.LogError("COIN PREFAB IS NULL! Assign it in the Inspector.");
        }

        Destroy(gameObject);
    }
}
