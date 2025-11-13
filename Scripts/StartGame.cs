using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    // This method will be called when the "Start Game" button is clicked
    /// Loads the game scene.
    /// Replaces the hardcoded "GameScreen" scene name with the actual name of the game scene. 
    /// Uses the SceneManager API to load the scene.
    public void LoadGameScene()
    {
        SceneManager.LoadScene("GameScreen");
    }
}
