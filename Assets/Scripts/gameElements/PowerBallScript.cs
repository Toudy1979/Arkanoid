using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerBallScript : MonoBehaviour
{
    private GameManager gameManager;

    [SerializeField] AudioClip[] powerBallClips;
    
    

    private void Start()
    {
        gameManager = GameObject.FindGameObjectWithTag("gameManager").GetComponent<GameManager>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("bridge"))
        {
            gameManager.SetPower(this.gameObject);
            SoundsManager.instance.RandomPlaySoundEffect(powerBallClips, transform, 1f);
            Destroy(this.gameObject);
        }

        if (collision.gameObject.CompareTag("bottom"))
        {
            Destroy(this.gameObject);
            
        }
    }
}
