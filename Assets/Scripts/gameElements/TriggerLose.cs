using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerLose : MonoBehaviour
{
    //[SerializeField] GameManager gameManager;
    //GameObject GameManager;
    GameManager gameManager;
    private GameObject ball;
    private BallScript ballScript;
    //[SerializeField] AudioClip[] lostLifeClips;




    private void Start()
    {
        ball = GameObject.FindGameObjectWithTag("ball");
        gameManager = GameObject.FindGameObjectWithTag("gameManager").GetComponent<GameManager>();
        //ballScript = ball.GetComponent<BallScript>();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
       // Debug.Log($"collision {collision.tag}");
        
        if (collision.CompareTag("ball"))
        {
            gameManager.BallList.Remove(collision.gameObject);
            Destroy(collision.gameObject);
            gameManager.NumBalls--;
            if (gameManager.NumBalls < 1)
            {
                //SoundsManager.instance.RandomPlaySoundEffect(lostLifeClips, transform, 1f);
                
                gameManager.Death();
            }
        }

      
       
    }
}
