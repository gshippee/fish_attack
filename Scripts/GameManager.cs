using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public TextMeshProUGUI finalScoreText;  
    public GameObject gameOverUI; // Assign this in the inspector

    /// Initializes the GameManager singleton instance and object pool on startup.
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else if (Instance != this)
            Destroy(gameObject);
    }

    /// Triggers the game over sequence by updating the UI.
    /// Sets the final score text, disables the player gameObject, 
    /// stops enemy spawning, and activates the gameOverUI panel.
    public void TriggerGameOver()
    {
        finalScoreText.text = "Final Score: " + ScoreManager.Instance.score;
        GameObject player = GameObject.Find("PlayerFish");
        player.SetActive(false);
        EnemyPoolManager.Instance.Stop();
        gameOverUI.SetActive(true);
    }

    /// Restarts the game by loading the GameScreen scene and hiding the game over UI.
    public void PlayAgain()
    {
        gameOverUI.SetActive(false);
        SceneManager.LoadScene("GameScreen");
    }

    /// Quits the game by calling Application.Quit() to exit the application.
    public void QuitGame()
    {
        // Quit the application
        Application.Quit();
    }
}
