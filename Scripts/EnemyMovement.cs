using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 1.5f; // Default speed
    public Transform playerTransform; // The target the enemy will move towards

    // Method to set the enemy's speed
    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    private void Update()
    {
        if (playerTransform != null)
        {
            // Move towards the player at the current speed
            transform.position = Vector2.MoveTowards(transform.position, playerTransform.position, speed * Time.deltaTime);
        }
    }
}