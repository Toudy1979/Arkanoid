using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BridgeScript : MonoBehaviour
{
    Rigidbody2D rb2D;
    Vector3 input;
    

    [SerializeField] float moveSpeed = 10.0f;
    [SerializeField] Vector2 ballDirection = new(1, 4);
    [SerializeField] AudioClip[] LaserClips;
    


    [SerializeField] private GameObject laserPref;
    private GameObject laser;
    
    private GameObject bridge;

   
    public bool LaserActive { get; set; }

    private void Awake()
    {

        bridge = GameObject.FindGameObjectWithTag("bridge");

    }


    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>(); 
               
        LaserActive = false;
    }

   
    void Update()
    {
        float inputX = Input.GetAxis("Horizontal");
        input = new Vector3(inputX, 0, 0);
        if (transform.childCount > 0 && Input.GetButton("Fire1"))
        {
            BallScript ballScript = GetComponentInChildren<BallScript>();
            ballScript.Lunch(ballDirection);
        }

        if (LaserActive && Input.GetButtonDown("Jump"))
        {
            laser = Instantiate(laserPref, new Vector3(transform.position.x, transform.position.y + 0.5f, 
            transform.position.z), Quaternion.identity);
            SoundsManager.instance.RandomPlaySoundEffect(LaserClips, transform, 1f);
        }
                
    }

    private void FixedUpdate()
    {
        Vector3 move = input * moveSpeed * Time.fixedDeltaTime;
        rb2D.velocity = move;
    }

    public void DestroyBridge()
    {
        
            Destroy(this.gameObject);
        
        
    }
   
}
