using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HighScoreController : MonoBehaviour
{
    [SerializeField] private GameObject highScoreEntry;
    [SerializeField] private Transform highScoreParent;

    List<GameObject> highScoreEntries = new();

    private void OnEnable()
    {
        Debug.Log("HighScoreController enabled");
        InputMannager.onHighScoreUpdated += UpdateHighScoreEntries;
        
    }

    private void OnDisable()
    {
        Debug.Log("HighScoreController disabled");
        InputMannager.onHighScoreUpdated -= UpdateHighScoreEntries;
    }


    private void UpdateHighScoreEntries(List<InputEntries> list)
    {
        Debug.Log(list.Count);
        for (int i = 0; i < list.Count; i++)
        {
            InputEntries entry = list[i];
            if (entry.score >0)
            {
                if (i >= highScoreEntries.Count)
                {
                    var inst = Instantiate(highScoreEntry, Vector3.zero, Quaternion.identity);
                    inst.transform.SetParent(highScoreParent, false);

                    highScoreEntries.Add(inst);
                }


                var text = highScoreEntries[i].GetComponentsInChildren<TMPro.TextMeshProUGUI>();
                text[0].text = entry.playerName;
                text[1].text = entry.score.ToString();
            }
        }
    }



}
