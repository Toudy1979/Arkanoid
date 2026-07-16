using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserScript : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb2D;
    [SerializeField] float laserVelocity = 500;

    private void Start()
    {
        rb2D.velocity = Vector2.up * laserVelocity;
        GameObject ball = GameObject.FindGameObjectWithTag("ball");
        Physics2D.IgnoreCollision(ball.GetComponent<Collider2D>(), GetComponent<Collider2D>());
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("border"))
        {
            Destroy(this.gameObject);
        }
        if (collision.gameObject.CompareTag("staticbrick"))
        {
            Destroy(this.gameObject);
        }
    }
    /*private void Update()
    {
        if(transform.position.y > 4.25)
            Destroy(this.gameObject);
    }*/
}
