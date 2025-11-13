using UnityEngine;
using System.Collections;

public class EnemyCollisionHandler : MonoBehaviour
    {
    /// <summary>
    /// Handles collisions between this enemy and other game objects. 
    /// Collisions with the player trigger game over. 
    /// Collisions with other enemies increase score and destroy both.
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerFish"))
        {
            HandleCollision(collision.gameObject);
            GameManager.Instance.TriggerGameOver();
        }
        else if (collision.CompareTag("EnemyFish"))
        {
            ScoreManager.Instance.IncreaseScore(1);
            HandleCollision(collision.gameObject);
        }
    }

    /// Handles collisions between this enemy and the collided game object. 
    /// Spawns a dead fish at the enemy's position.
    /// Delays returning both collided game objects to their object pools 
    /// to handle any ongoing interactions resulting from the collision.
    private void HandleCollision(GameObject collidedObject)
    {
        DeadFishPoolManager.Instance.GetFromPool(transform.position);

        // Delayed return to pool to handle ongoing interactions
        StartCoroutine(DelayedReturnToPool(this.gameObject));
        StartCoroutine(DelayedReturnToPool(collidedObject));
    }

    /// Delays returning the given GameObject to the enemy pool for a short time.
    /// This allows any interactions resulting from a collision to complete before the enemy is pooled.
    private IEnumerator DelayedReturnToPool(GameObject gameObject)
    {
        yield return new WaitForSeconds(0.1f); // Adjust the delay as needed
        EnemyPoolManager.Instance.ReturnToPool(gameObject);
    }
}
