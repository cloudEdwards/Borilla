using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move : MonoBehaviour
{


    public Animator anim;
    public Rigidbody2D rb;
    public float jumpForce;
    public float playerSpeed;
    public float airSpeedFriction = 0.3f;
    public Vector2 jumpHeight;
    private bool isOnGround;
    public float positionRadius;
    public LayerMask ground;
    public Transform playerpos;



    void Start()
    {
        Collider2D[] colliders = gameObject.transform.GetComponentsInChildren<Collider2D>();
        for (int i = 0; i < colliders.Length; i++)
        {
            for(int k = i +1; k < colliders.Length; k++)     
            {
                Physics2D.IgnoreCollision(colliders[i], colliders[k]);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        isOnGround = Physics2D.OverlapCircle(playerpos.position, positionRadius, ground);
        if(isOnGround && Input.GetKeyDown(KeyCode.Space))
        {
            // Debug.Log("jumping");
            rb.AddForce(Vector2.up * jumpForce);
        }
        
        if(Input.GetAxisRaw("Horizontal") != 0)
        {
            float playerCurrentSpeed = playerSpeed;

            if (! isOnGround) {
                playerCurrentSpeed *= airSpeedFriction;
            }

            if(Input.GetAxisRaw("Horizontal") > 0)
            {
                anim.Play("walk");
                rb.AddForce(Vector2.right * playerCurrentSpeed);
            }
            else
            {
                anim.Play("walkback");
                rb.AddForce(Vector2.left * playerCurrentSpeed);  
            }
        }
        else
        {
            anim.Play("New Animation");
        }
    }
}
