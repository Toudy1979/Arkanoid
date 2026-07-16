using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SoundsManager : MonoBehaviour
{
    public static SoundsManager instance;

    [SerializeField] private AudioSource audioEffects;

    

    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        if (instance == null)
        {
            instance = this;
        }
       
    }


    public void RandomPlaySoundEffect(AudioClip[] clip, Transform spawnTransform, float volume)
    {

        //losowa liczba
        int rand = Random.Range(0, clip.Length);

        // tworzy obiekt
        AudioSource audioSource = Instantiate(audioEffects, spawnTransform.position, Quaternion.identity);

        // przypisuje clip
        audioSource.clip = clip[rand];

        // g³oœnoœæ
        audioSource.volume = volume;

        //odtwarzanie
        audioSource.Play();

        // d³ugoœæ klipu
        float clipLength = audioSource.clip.length;

        //niszczenie obiektu
        Destroy(audioSource.gameObject, clipLength);
    }

   
}
