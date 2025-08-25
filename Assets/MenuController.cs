using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void SetDifficulty(float aiSpeed)
    {
        // PlayerPrefs is a simple way to save data that persists between scenes/game sessions.
        PlayerPrefs.SetFloat("Difficulty", aiSpeed);

        // Load the main game scene. Make sure the name matches your scene's name!
        SceneManager.LoadScene("SampleScene"); 
    }

    public void QuitGame()
    {
        Debug.Log("QUIT GAME"); // This message shows in the editor
        Application.Quit(); // This only works in a built version of the game
    }
}