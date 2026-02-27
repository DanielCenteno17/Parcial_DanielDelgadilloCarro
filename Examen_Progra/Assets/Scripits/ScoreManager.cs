using UnityEngine;
using TMPro; 

public class ScoreManager : MonoBehaviour
{
    
    public static ScoreManager instance;
    
    public TextMeshProUGUI scoreText;
    private int score = 0;

    void Awake()
    {
        instance = this;
    }

    public void AddPoint()
    {
        score++; 
        scoreText.text = "Score: " + score; 
    }
}