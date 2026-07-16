using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private BallScript ballScript;
    private BridgeScript bridgeScript;
    private UIScript uIScript;

    [SerializeField] private GameObject ballPref;
    [SerializeField] private GameObject bridgePref;
    [SerializeField] Transform bridgeStartPos;
    [SerializeField] Transform ballStartPos;
    [SerializeField] AudioClip[] lostLifeClips;
    [SerializeField] AudioClip[] lostPowerClips;
    [SerializeField] AudioClip[] victoryClips;
    [SerializeField] AudioClip[] gameOverClips;

    private float timeToEnd = 10.0f;
    private int startLifes;

    GameObject ball;
    GameObject bridge;
    
    GameData gameData;
    HighScoreManager highScoreManager;

    public int CountBricks { get; set; }
    public int NumBalls { get; set; }

    Vector2 ballDirection = new(1, 4);

    public List<GameObject> BallList { get; set; }
    private void Awake()
    {
        gameData = GameObject.FindGameObjectWithTag("gameData").GetComponent<GameData>();
        highScoreManager = GameObject.FindGameObjectWithTag("gameData").GetComponent<HighScoreManager>();
        uIScript = GameObject.FindGameObjectWithTag("canvas").GetComponent<UIScript>();
        CountBricks = GameObject.FindGameObjectsWithTag("brick").Length;
        
    }


    void Start()
    {
        BallList = new List<GameObject>();
        startLifes = gameData.Lives;
        gameData.CurentScene = SceneManager.GetActiveScene().buildIndex;
        uIScript.LevelTime = 0;
        Debug.Log($"liczba cegie³ {CountBricks}");
        if (SceneManager.GetActiveScene().buildIndex == 3)
        {
            NewGame();            
        }
        else
        {
            Restart();
        }
        //NewGame();
    }

   private void Update()
   {
        CountBricks = GameObject.FindGameObjectsWithTag("brick").Length;
        if (CountBricks <= 0)
        {
            NextLevel();
        }

        foreach (GameObject ball in BallList)
        {
            Rigidbody2D rb2d = ball.GetComponent<Rigidbody2D>();

            if (rb2d.velocity.magnitude > 20)
            {
                rb2d.velocity = rb2d.velocity.normalized * 20;
            }
            if (rb2d.velocity.magnitude < 2)
            {
                rb2d.velocity = rb2d.velocity.normalized * 2;
            }

        }
        highScoreManager.SetHighScoreIfGreater(gameData.Score);


    }
    public void Restart()
    {
        BallList.Clear();   
        bridge =  Instantiate(bridgePref, bridgeStartPos.position, Quaternion.identity);
        
        bridgeScript = bridge.GetComponent<BridgeScript>();
        ball = Instantiate(ballPref, ballStartPos.position, Quaternion.identity);
       
        ballScript = ball.GetComponent<BallScript>();
        ballScript.Catch(bridge.transform);

        BallList.Add(ball);
        
        NumBalls = BallList.Count;
    }
    public void NewGame()
    {
        
        gameData.Lives = 3;
        gameData.Score = 0;
        Restart();
    }
   
    
    public void NextLevel()
    {
        int endTime = Mathf.FloorToInt(uIScript.LevelTime);
        int bonusLifes = 0;
        int endlifes = gameData.Lives;
        if (endTime < 101)
        {
            bonusLifes++;
        }
        if (endlifes == startLifes)
        {
            bonusLifes++;
        }
        gameData.Lives += bonusLifes;
        gameData.Score -= endTime;
        SoundsManager.instance.RandomPlaySoundEffect(victoryClips, transform, 1f);
        SceneManager.LoadScene(1);
        /*
        if (SceneManager.sceneCountInBuildSettings > SceneManager.GetActiveScene().buildIndex + 1)
        {
            SoundsManager.instance.RandomPlaySoundEffect(victoryClips, transform, 1f);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            uIScript.time = 0;
            
        }
        else {
            SceneManager.LoadScene(5);
            SoundsManager.instance.RandomPlaySoundEffect(victoryClips, transform, 1f);
        }*/
    }

    public void Death()
    {   
        gameData.Lives--;
        
        SoundsManager.instance.RandomPlaySoundEffect(lostLifeClips, transform, 1f);
        bridgeScript.DestroyBridge();
        StopAllCoroutines();
        
        if (gameData.Lives > 0)
        {
            Restart();
        }
        else {
            bridgeScript.DestroyBridge();
            GameOver();
            
        }
    }
    public GameObject NewBall(GameObject ball)
    {
        //GameObject nextBall = Instantiate(ballPref, ball.transform.position, Quaternion.identity);
        GameObject nextBall = Instantiate(ball, ball.transform.position, Quaternion.identity);
        Rigidbody2D rb2d = nextBall.GetComponent<Rigidbody2D>();
        BallScript ballScript = ball.GetComponent<BallScript>();
        rb2d.simulated = true;
        rb2d.velocity = ball.GetComponent<Rigidbody2D>().velocity.normalized * ballScript.ballSpeed;


        return nextBall;
    }

    public void SetPower(GameObject powerBall)
    {
        if (bridge.transform.childCount > 0)
        {
            ballScript.Lunch(ballDirection);
        }
        gameData.Score += 50;
        
        string tag = powerBall.tag;
       
        if (tag == "powFaster")
        {
            StartCoroutine(Fast());
        }
        if (tag == "powSlower")
        {
            StartCoroutine(Slow());            
        }
        if (tag == "powLaser")
        {
            StartCoroutine(Laser());            
        }
        if (tag == "powDeath")
        {
            
            foreach (GameObject ball in BallList) {
                Destroy(ball.gameObject);
            }
            BallList.Clear();
            //SoundsManager.instance.RandomPlaySoundEffect(lostLifeClips, transform, 1f);
            Death();
        }
        if(tag == "powBigBall")
        {
            
            StartCoroutine(Big());
        }
        if (tag == "powMultiBall")
        {
            
            List<GameObject> TempList = new();
            
            foreach (GameObject ball in BallList)
            {
                TempList.Add(NewBall(ball));

                TempList.Add(NewBall(ball));
                
            }

            foreach (GameObject ball in TempList)
            {
                BallList.Add(ball);
                
            }
            NumBalls = BallList.Count;
            Debug.Log($"number balls {NumBalls}");
            
        }
        if (tag == "powShrinkBridge")
        {
            StartCoroutine(Shrink());
            
        }
        if (tag == "powExpandBridge")
        {
            StartCoroutine(Expand());
            
        }
    }

    IEnumerator Fast()
    {
        foreach (GameObject ball in BallList)
        {
            Rigidbody2D rb2d = ball.GetComponent<Rigidbody2D>();
            rb2d.velocity *= 2;
               
        }
        yield return new WaitForSeconds(timeToEnd);
        SoundsManager.instance.RandomPlaySoundEffect(lostPowerClips, transform, 1f);
        foreach (GameObject ball in BallList)
        {
            Rigidbody2D rb2d = ball.GetComponent<Rigidbody2D>();
            rb2d.velocity /= 2;
        }
    }

    IEnumerator Slow()
    {
        foreach (GameObject ball in BallList)
        {
            Rigidbody2D rb2d = ball.GetComponent<Rigidbody2D>();
            rb2d.velocity /= 2;
            
        }
        yield return new WaitForSeconds(timeToEnd);
        SoundsManager.instance.RandomPlaySoundEffect(lostPowerClips, transform, 1f);
        foreach (GameObject ball in BallList)
        {
            Rigidbody2D rb2d = ball.GetComponent<Rigidbody2D>();
            rb2d.velocity *= 2;
        }
    }

    IEnumerator Expand()
    {
        bridge.transform.localScale = new Vector3(bridge.transform.localScale.x * 2, bridge.transform.localScale.y,
        bridge.transform.localScale.z);
        yield return new WaitForSeconds(timeToEnd);
        SoundsManager.instance.RandomPlaySoundEffect(lostPowerClips, transform, 1f);
        if (bridge != null)
        {
            bridge.transform.localScale = new Vector3(bridge.transform.localScale.x / 2, bridge.transform.localScale.y,
                bridge.transform.localScale.z);
        }       
    }
    IEnumerator Shrink()
    {
        bridge.transform.localScale = new Vector3(bridge.transform.localScale.x / 2, bridge.transform.localScale.y,
        bridge.transform.localScale.z);
        yield return new WaitForSeconds(timeToEnd);
        SoundsManager.instance.RandomPlaySoundEffect(lostPowerClips, transform, 1f);
        if (bridge != null)
        {
            bridge.transform.localScale = new Vector3(bridge.transform.localScale.x * 2, bridge.transform.localScale.y,
            bridge.transform.localScale.z);
        }
    }
    IEnumerator Big()
    {
        foreach (GameObject ball in BallList)
        {
            Transform transform = ball.GetComponent<Transform>();
            transform.localScale = new Vector3(transform.localScale.x * 1.5f, transform.localScale.y * 1.5f,
             transform.localScale.z);
            
        }
        yield return new WaitForSeconds(timeToEnd);
        SoundsManager.instance.RandomPlaySoundEffect(lostPowerClips, transform, 1f);
        foreach (GameObject ball in BallList) 
        {
            Transform transform = ball.GetComponent<Transform>();
            transform.localScale = new Vector3(transform.localScale.x / 1.5f, transform.localScale.y / 1.5f,
                 transform.localScale.z);
        }        
    }

    IEnumerator Laser()
    {
        if (bridge.transform.childCount > 0)
        {
            ballScript.Lunch(ballDirection);
        }
        if (bridge != null)
        {
            bridgeScript.LaserActive = true;
            yield return new WaitForSeconds(timeToEnd);
            SoundsManager.instance.RandomPlaySoundEffect(lostPowerClips, transform, 1f);
            bridgeScript.LaserActive = false;
        }
    }

    public void GameOver()
    {
        SoundsManager.instance.RandomPlaySoundEffect(gameOverClips, transform, 1f);
        gameData.Score -= Mathf.FloorToInt(uIScript.LevelTime);

        SceneManager.LoadScene(2);
    }
}
