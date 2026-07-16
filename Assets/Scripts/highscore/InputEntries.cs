
using System;

[Serializable]
public class InputEntries 
{
    public string playerName;
    public int score;


    public InputEntries(string name, int score)
    {
        playerName = name;
        this.score = score;
    }
}
