using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    // This is a static instance, meaning there's only one GameManager in the whole game
    // and we can access it from any other script without needing a direct reference.
    public static GameManager instance;

    public int playerScore;
    public int aiScore;
    public TextMeshProUGUI playerScoreText;
    public TextMeshProUGUI aiScoreText;
    
    // We will set the AI's speed from here later
    public float aiSpeed;

    private void Awake()
    {
        // Set up the singleton pattern
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        aiSpeed = PlayerPrefs.GetFloat("Difficulty", 8f);
    }

    public void PlayerScores()
    {
        playerScore++;
        // Update the text on screen
        playerScoreText.text = playerScore.ToString();
    }

    public void AIScores()
    {
        aiScore++;
        // Update the text on screen
        aiScoreText.text = aiScore.ToString();
    }
}