using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.VisualScripting;

public class NextLevelController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI livesText;
    [SerializeField] TextMeshProUGUI scoreText;
    private GameData gameData;
    private void Start()
    {
        gameData = GameObject.FindGameObjectWithTag("gameData").GetComponent<GameData>();
    }
    private void Update()
    {
        livesText.text = "Lives: " + gameData.Lives;
        scoreText.text = " Score: " + gameData.Score;
    }


    
    public void LoadNextLevel()
    {
        if (SceneManager.sceneCountInBuildSettings > gameData.CurentScene + 1)
        {
            
            SceneManager.LoadScene(gameData.CurentScene + 1);
            
        }
        else
        {
            SceneManager.LoadScene(4);  
        }
        
    }
}
