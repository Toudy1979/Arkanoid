using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BrickScript : MonoBehaviour
{
    private int brickScore = 10;
    private int laserScore = 5;

    GameManager gameManager;
    
    [SerializeField] GameObject powFaster;
    [SerializeField] GameObject powSlower;
    [SerializeField] GameObject powDeath;
    [SerializeField] GameObject powLaser;
    [SerializeField] GameObject powExpandBrick;
    [SerializeField] GameObject powShrinkBrick;
    [SerializeField] GameObject powMultiBall;
    [SerializeField] GameObject powBigBall;

    [SerializeField] AudioClip[] brickClips;
    [SerializeField] AudioClip[] brickClips1;
    [SerializeField] AudioClip[] LaserClips;

    [SerializeField] int health = 1;
    SpriteRenderer spr;
    

    GameData gameData;

    private void Awake()
    {
        spr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        gameManager = GameObject.FindGameObjectWithTag("gameManager").GetComponent<GameManager>();
        gameData = GameObject.FindGameObjectWithTag("gameData").GetComponent<GameData>();
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
       if (collision.gameObject.CompareTag("ball"))
        {
            health--;
            gameData.Score += brickScore;
            
            Debug.Log($"score {gameData.Score}");
            
            if (health > 0)
            {
                ChangeColour(health);
                SoundsManager.instance.RandomPlaySoundEffect(brickClips1, transform, 1f);
            }
            else if (health <= 0)
            {
                ExtraPower();
                //gameManager.CountBricks--;
                Debug.Log($"liczba cegie³ {gameManager.CountBricks}");
                SoundsManager.instance.RandomPlaySoundEffect(brickClips, transform, 1f);
                Destroy(this.gameObject);
            }
            
       }

       if (collision.gameObject.CompareTag("laser"))
        {
            health--;
            gameData.Score += laserScore;
            Debug.Log($"score {gameData.Score}");
            SoundsManager.instance.RandomPlaySoundEffect(brickClips, transform, 1f);
            ChangeColour(health);
            if (health <= 0)
            {
                //gameManager.CountBricks--;
                Debug.Log($"liczba cegie³ {gameManager.CountBricks}");
                ExtraPower();
               
                Destroy(this.gameObject);
               
            }
            Destroy(collision.gameObject);

        }
    }
    private void ChangeColour(int health) {
        if (health == 5) {
            spr.color = new Color32(255, 0, 0, 255);
        }
        else if (health == 4)
        {
            spr.color = new Color32(0, 255, 255, 255);
        }
        else if (health == 3)
        {
            spr.color = new Color32(0, 255, 0, 255);
        }
        else if (health == 2)
        {
            spr.color = new Color32(0, 0, 255, 255);
        }
        else if (health == 1)
        {
            spr.color = new Color32(255, 0, 255, 255);
        }
    }
    private void ExtraPower()
    {
        int bonusChanse = Random.Range(1, 11);

        if (bonusChanse > 7)
        {
            int bonusNum = Random.Range(1, 9);
            switch (bonusNum)
            {
                case 1: { Instantiate(powFaster, transform.position, Quaternion.identity); break; }
                case 2: { Instantiate(powSlower, transform.position, Quaternion.identity); break; }
                case 3: { Instantiate(powExpandBrick, transform.position, Quaternion.identity); break; }
                case 4: { Instantiate(powShrinkBrick, transform.position, Quaternion.identity); break; }
                case 5: { Instantiate(powBigBall, transform.position, Quaternion.identity); break; }
                case 6: { Instantiate(powMultiBall, transform.position, Quaternion.identity); break; }
                case 7: { Instantiate(powLaser, transform.position, Quaternion.identity); break; }
                case 8: { Instantiate(powDeath, transform.position, Quaternion.identity); break; }
                default: break;
            }
        }
    }
}
