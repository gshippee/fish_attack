using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Camera mainCamera;
    private float cameraHalfWidth;
    private float cameraHalfHeight;

    public float speed = 2f;

    /// Initializes camera-related variables.
    /// 
    /// Gets a reference to the main camera and calculates the half-widths and half-heights
    /// based on its viewport size and orthographic size. This allows us to later clamp the 
    /// player's position within the camera's view.
    private void Start()
    {
        mainCamera = Camera.main;

        // Calculate half of the camera's width and height
        cameraHalfWidth = mainCamera.orthographicSize * mainCamera.aspect;
        cameraHalfHeight = mainCamera.orthographicSize;
    }

    /// Updates the player's position based on input, speed, and camera boundaries each frame.
    private void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        // Calculate the new position based on input and speed
        Vector2 newPosition = (Vector2)transform.position + new Vector2(horizontalInput, verticalInput) * speed * Time.deltaTime;

        // Calculate the camera boundaries
        float minX = mainCamera.transform.position.x - cameraHalfWidth;
        float maxX = mainCamera.transform.position.x + cameraHalfWidth;
        float minY = mainCamera.transform.position.y - cameraHalfHeight;
        float maxY = mainCamera.transform.position.y + cameraHalfHeight;

        // Clamp the player's position within the camera boundaries
        newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
        newPosition.y = Mathf.Clamp(newPosition.y, minY, maxY);

        // Update the player's position
        transform.position = newPosition;
    }
}
