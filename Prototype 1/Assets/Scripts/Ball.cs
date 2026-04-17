using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed = 5f;
    public void Start()
    {
        rb = GetComponent<Rigidbody2D>(); 
        transform.position = new Vector2(0,0);

        bool isRight = Random.value >= .5f;
        float xVelocity = -1f;
       
        if (isRight)
        {
        xVelocity = 1f;
        }

        float yVelocity = Random.Range(-1f, 1f);

        rb.velocity = new Vector2(xVelocity, yVelocity) * speed;
    }

    void Update()
    {
        
    }
}
