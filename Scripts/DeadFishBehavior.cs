using UnityEngine;

public class DeadFishBehavior : MonoBehaviour
{
    /// Returns the fish to an object pool when it becomes invisible to the camera.
    private void OnBecameInvisible()
    {
        DeadFishPoolManager.Instance.ReturnToPool(gameObject);
    }
}
