using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BridgeBouncing : MonoBehaviour
{
    CapsuleCollider2D capsuleCollider;

    private void Awake()
    {
        capsuleCollider = GetComponent<CapsuleCollider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("ball"))
        {
            // ustalenie pozycji odbicia

            float relativePosision = (collision.transform.position.x - transform.position.x) / capsuleCollider.bounds.size.x;
            // odbicie na podstawie pozycji
            collision.gameObject.GetComponent<Rigidbody2D>().velocity = new Vector2(relativePosision, 1).normalized *
                collision.gameObject.GetComponent<Rigidbody2D>().velocity.magnitude;

        }

    }
}
