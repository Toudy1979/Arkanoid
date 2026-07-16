using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameData : MonoBehaviour
{
    public int Score {  get; set; }
    public int Lives {  get; set; }
    public int CurentScene { get; set; } = 0;

    public int HighScore { get; set; } = 0;
    
    
    

void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
       
    }    
}
