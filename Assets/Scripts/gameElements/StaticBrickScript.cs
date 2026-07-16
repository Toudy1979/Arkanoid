using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StaticBrickScript : MonoBehaviour
{
    [SerializeField] AudioClip[] brickClips;
    [SerializeField] AudioClip[] LaserClips;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("ball"))
        {
            
                SoundsManager.instance.RandomPlaySoundEffect(brickClips, transform, 1f);
                
        }

        

        if (collision.gameObject.CompareTag("laser"))
        {
           SoundsManager.instance.RandomPlaySoundEffect(LaserClips, transform, 1f);

        }
    }
}
