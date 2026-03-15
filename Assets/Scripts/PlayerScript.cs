using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public Rigidbody2D rb;
    private Vector2 moveInput;

    public float moveSpeed = 10f;
    public float acceleration = 7f;
    public float deceleration = 7f;
    public float velPower = 0.9f;
    public float frictionAmount = 0.5f;

    public Transform groundCheckPoint;
    public Vector2 groundChecksize = new Vector2(1,1);
    public LayerMask groundLayer;
    public float coyoteBufferTime = 0.2f;
    public float jumpBufferTime = 0.1f;

    public float jumpForce = 10f;
    public float jumpCutMultiplier = 0.5f;
    public float gravityScale = 1f;
    public float fallGravityMultiplier = 2f;

    private bool isGrounded = true;
    private float lastGroundedTime = 0;
    private float lastJumpTime = 0;
    private bool isJumping;
    private bool jumpInputReleased;


    private void Update()
    {
        bool jumpSpacebar;
        bool jumpSpacebarReleased;
        #region INPUT HANDLER
		moveInput.x = Input.GetAxisRaw("Horizontal");
		moveInput.y = Input.GetAxisRaw("Vertical");
        jumpSpacebar = Input.GetKeyDown("space");
        jumpSpacebarReleased = Input.GetKeyUp("space");
        #endregion INPUT HANDLER
        

        //checks if set box overlaps with ground
        if (Physics2D.OverlapBox(groundCheckPoint.position, groundChecksize, 0, groundLayer)) {
            isGrounded = true;
            lastGroundedTime = coyoteBufferTime;

            // if travelling downwards and landing on ground, no longer jumping
            if (rb.velocity.y < 0) {
                isJumping = false;
            }
        } else {
            isGrounded = false;
        }

        #region Run
        //calculate the direction we want to move in and our desired velocity
        float targetSpeed = moveInput.x * moveSpeed;
        //calculate difference between current velocity and desired velocity
        float speedDif = targetSpeed - rb.velocity.x;
        //change acceleration rate depending on situation
        float accelate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration;
        //applies acceleration to speed difference, the raises to a set power so acceleration increases with higher speeds 
        //finally multiplies by sign to reapply direction
        float movement = Mathf.Pow(Mathf.Abs(speedDif) * accelate, velPower) * Mathf.Sign(speedDif);
        //applies force force to rigidbody, multiplying by Vector2.right so that it only affects X axis 
        rb.AddForce(movement * Vector2.right);
        #endregion Run


        #region Friction
        //check if we're grounded and that we are trying to stop (not pressing forwards or backwards)
        if (lastGroundedTime > 0 && Mathf.Abs(moveInput.x) < 0.01f) {
            //then we use either the friction amount (~ 0.2) or our velocity
            float amount = Mathf.Min(Mathf.Abs(rb.velocity.x), Mathf.Abs(frictionAmount));
            //sets to movement direction 
            amount *= Mathf.Sign(rb.velocity.x);
            //applies force against movement direction 
            rb.AddForce(Vector2.right * -amount, ForceMode2D.Impulse);
        }
        #endregion Friction

        #region Jump
        if (lastGroundedTime > 0 && ! isJumping && jumpSpacebar) {
            Jump();
        }

        if (jumpSpacebarReleased) {
            JumpCut();
        }

        if (jumpSpacebarReleased) {
            jumpInputReleased = true;
        }
        #endregion 

        #region Jump Gravity
        if (rb.velocity.y < 0) {
            rb.gravityScale = gravityScale * fallGravityMultiplier;
        } else {
            rb.gravityScale = gravityScale;
        }
        #endregion


        #region Timer
        lastGroundedTime -= Time.deltaTime;
        lastJumpTime -= Time.deltaTime;
        #endregion
    }

    private void Jump()
    {
        //apply force, using impluse force mode 
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D. Impulse);
        lastGroundedTime = 0;
        lastJumpTime = jumpBufferTime;
        isJumping = true;
        jumpInputReleased = false;
    }

    public void JumpCut()
    {
        if (rb.velocity.y > 0 && isJumping){
            Debug.Log("CUT");
            //reduces current y velocity by amount (0 1)
            rb.AddForce(Vector2.down * rb.velocity.y * (1 - jumpCutMultiplier), ForceMode2D. Impulse);
            jumpInputReleased = true;
            lastJumpTime = 0;
        }
    }

}