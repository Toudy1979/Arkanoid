using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverControler : MonoBehaviour
{

    GameData gameData;
    public void LoadMenuScene()
    {
        gameData = GameObject.FindGameObjectWithTag("gameData").GetComponent<GameData>();
        gameData.CurentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(0);
    }
}
