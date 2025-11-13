using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class getsize : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        // Get the SpriteRenderer component when the object is initialized
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Check if the SpriteRenderer component exists
        if (spriteRenderer != null)
        {
            // Get the sprite from the SpriteRenderer
            Sprite sprite = spriteRenderer.sprite;

            // Calculate the sprite dimensions
            int spriteWidth = (int)sprite.rect.width;
            int spriteHeight = (int)sprite.rect.height;

            // Log the sprite dimensions
            Debug.Log("Sprite Width: " + spriteWidth);
            Debug.Log("Sprite Height: " + spriteHeight);
        }
        else
        {
            Debug.LogError("SpriteRenderer component not found!");
        }
    }
}
