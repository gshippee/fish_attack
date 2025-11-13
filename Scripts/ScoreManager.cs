using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    public Image[] digitImages; // Assign in Inspector
    /// Array of Sprite assets representing digits 0-9 to display the score value  
    public Sprite[] numberSprites; // Assign 0-9 sprites in order
    public int score = 0;

    /// Ensures only one instance of ScoreManager exists by destroying 
    /// duplicate instances. Also sets the static Instance field to 
    /// reference this instance.
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
            Destroy(gameObject);

    }

    /// Increases the score by the given amount and updates the score display.
    /// 
    /// This is a public method that can be called to increase the current score 
    /// value by the amount parameter. It adds the amount to the score field, 
    /// then calls the private UpdateScoreDisplay() method to update the on-screen 
    /// score display.
    public void IncreaseScore(int amount)
    {
        score += amount;
        UpdateScoreDisplay();
    }

    /// Updates the on-screen score display by looping through each digit image 
    /// GameObject, calculating the appropriate digit for that place value based
    /// on the current score value, and setting the sprite for that digit image
    /// accordingly.
    private void UpdateScoreDisplay()
    {
        for (int i = 0; i < digitImages.Length; i++)
        {
            int digit = (score / (int)Mathf.Pow(10, digitImages.Length - 1 - i)) % 10;
            digitImages[i].sprite = numberSprites[digit];
        }
    }
}
