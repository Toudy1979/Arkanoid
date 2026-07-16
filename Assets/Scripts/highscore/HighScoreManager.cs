using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HighScoreManager : MonoBehaviour
{
    private GameData gameData;
    
    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        gameData = GameObject.FindGameObjectWithTag("gameData").GetComponent<GameData>();

    }

    private void Start()
    {
        SetLatestHighScore();
    }

    private void SetLatestHighScore()
    {
        gameData.HighScore = PlayerPrefs.GetInt("Highscore", 0);
    }

    private void SaveHighScore(int score)
    {
        PlayerPrefs.SetInt("Highscore", score);
    }

    public void SetHighScoreIfGreater(int score)
    {
        if (score > gameData.HighScore)
        {
            gameData.HighScore = score;
            SaveHighScore(gameData.HighScore);
        }
    }
}
