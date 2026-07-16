using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIScript : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] TextMeshProUGUI livesText;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI highScoreText;

    GameData gameData;

    [HideInInspector]
    public float LevelTime { get; set; } = 0;

    private void Awake()
    {
        //DontDestroyOnLoad(this.gameObject);
        gameData = GameObject.FindGameObjectWithTag("gameData").GetComponent<GameData>(); 
    }

    private void Update()
    {
        LevelTime += Time.deltaTime;
        timeText.text = "Time: " + Mathf.Floor(LevelTime);

        livesText.text = "Lives: " + gameData.Lives;

        scoreText.text = "Score: " + gameData.Score;

        highScoreText.text = "High Score: " + gameData.HighScore;
    }
}
