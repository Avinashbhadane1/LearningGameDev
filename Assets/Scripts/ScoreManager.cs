using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Text scoreText;
    public Text highScoreText;
    private int score = 0;  
    private int highScore = 0;
    public Transform player;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        score = (int)player.position.z +7;
        scoreText.text = "Score: " + score.ToString();
        if(score > highScore)
        {
            highScore = score;
            highScoreText.text = "High Score: " + highScore.ToString();
        }
    }
}
