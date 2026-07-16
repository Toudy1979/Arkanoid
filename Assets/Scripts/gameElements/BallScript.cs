using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallScript : MonoBehaviour
{
    [SerializeField] AudioClip[] borderClips;
    [SerializeField] AudioClip[] bridgeClips;
    public float ballSpeed = 100.0f;
    
    public Rigidbody2D rb2D;
   
    
    //Vector2 direction;
       
    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }

    


    public void Lunch(Vector2 direction)
    {
        transform.parent = null;
        rb2D.simulated = true;
        rb2D.velocity = direction.normalized * ballSpeed;

    }
    public void Catch(Transform parent)
    {
        transform.parent = parent;
        rb2D.simulated = false;
        rb2D.velocity = Vector2.zero;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("bridge"))
        {
            SoundsManager.instance.RandomPlaySoundEffect(bridgeClips, transform, 1f);
        }
        if (collision.gameObject.CompareTag("border"))
        {
            SoundsManager.instance.RandomPlaySoundEffect(borderClips, transform, 1f);
        }
    }

    /*private void FixedUpdate()
   {
       if (Started)
       {
           rb2D.velocity = direction * BallSpeed * Time.fixedDeltaTime;
           Started = false; 
           BallIsMoving = true;
       }
   }*/

}
