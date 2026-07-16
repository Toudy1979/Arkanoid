using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class InputMannager : MonoBehaviour
{
    [SerializeField] TMP_InputField inputField;
    [SerializeField] string filename;
    [SerializeField] GameObject addHighScore;
    [SerializeField] GameObject highScore;
    
    private GameData gameData;
    List<InputEntries> highscoreList = new();
    private int listSize = 7;

    public delegate void OnHighScoreUpdated(List<InputEntries> list);
    public static event OnHighScoreUpdated onHighScoreUpdated;

    public void Awake()
    {
        gameData = GameObject.FindGameObjectWithTag("gameData").GetComponent<GameData>();
        
        LoadHighScore();
        

    }
    /*private void Start()
    {
        LoadHighScore();
        Debug.Log("higscorecount" + highscoreList.Count);
    }*/

    private void LoadHighScore()
    {
        highscoreList = FileHandler.ReadListFromJSON<InputEntries>(filename);
        while (highscoreList.Count > listSize)
        {
            highscoreList.RemoveAt(listSize);
        }
        Debug.Log("higscorecount" + highscoreList.Count);
        for (int i = 0; i < highscoreList.Count; i++)
        {
            Debug.Log("higscorecount" + highscoreList[i].playerName + " " + highscoreList[i].score);
        }
        if (onHighScoreUpdated != null)
        {
            onHighScoreUpdated.Invoke(highscoreList);
        }
    }

    private void SaveHighScore()
    {
        FileHandler.SaveToJSON<InputEntries>(highscoreList, filename);
    }

    public void CheckHighScore(int score)
    {
        for (int i = 0; i < listSize; i++)
        {
            if (i >= highscoreList.Count || score > highscoreList[i].score)
            {
                
                addHighScore.SetActive(true);
                highScore.SetActive(false);
                break;

            }
            
        }
    }
    /*
    public void AddHighScoreToList(InputEntries element)
    {
        for (int i = 0; i < listSize; i++)
        {
            if (i >= higscoreList.Count || element.score > higscoreList[i].score)
            {
                higscoreList.Insert(i, element);
                while (higscoreList.Count > listSize)
                {
                    higscoreList.RemoveAt(listSize);
                }
                SaveHighScore();
                break;
            }
        }
    }*/

    public void AddNameToList()
    {
        for (int i = 0; i < listSize; i++)
        {
            if (i >= highscoreList.Count || gameData.Score > highscoreList[i].score)
            {
               
                highscoreList.Insert(i, new InputEntries(inputField.text, gameData.Score));
                inputField.text = "";
                while (highscoreList.Count > listSize)
                {
                    highscoreList.RemoveAt(listSize);
                }
                SaveHighScore();

                if (onHighScoreUpdated != null)
                {
                    onHighScoreUpdated.Invoke(highscoreList);
                }

                break;
            }
        }
        //SaveHighScore();
        //addHighScore.SetActive(false);
    }
}
