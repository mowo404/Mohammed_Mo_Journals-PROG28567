using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float dashSpeed;
    public float dashDuration;
    private float dashTime = 0f;
    private bool isDashing = false;
    private bool dashTriggered = false;
    public float maxSpeed;
    public float accelerationTime;
    public float coyoteTime;
    private float acceleration;
    public Rigidbody2D Rigidbody;
    public int doubleJumpValue = 1;
    private int doubleJump;
    public float playerSpeed;
    public float groundCheckDistance;
    private float gravity;
    public float apexHeight;
    public float apexTime;
    private float initialJumpSpeed;
    public float terminalSpeed;
    public enum FacingDirection
    {
        left, right
    }
    //variable to store the current direction
    public FacingDirection facingDirection;
    private bool jumpWasTriggered = false;
    private bool isJumping = false;
    private Coroutine coyoteCoroutine;
    public bool isGrounded = false;
    public LayerMask groundMask;

    void Start()
    {

        //declare accerlation variable
        acceleration = maxSpeed / accelerationTime;
        //declare value for gravity and jumpspeed
        gravity = -2 * apexHeight / (Mathf.Pow(apexTime, 2));
        initialJumpSpeed = 2 * apexHeight / apexTime;
        doubleJump = doubleJumpValue;

    }

    void Update()
    {
        //declaring player input variable
        Vector2 playerInput = new Vector2();
        
        //basic player movement script that increases the x value when left and right arrow is pressed
        if(Keyboard.current.leftArrowKey.isPressed)
        {
            //increase x position by 1 and the speed set in the explorer
            playerInput.x += 1f * playerSpeed;
            //change the direction when the left arrow is pressed
            facingDirection = FacingDirection.right;
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            //increase x position by 1 and the speed set in the explorer
            playerInput.x -= 1f * playerSpeed;
            //change the direction when the right arrow is pressed
            facingDirection = FacingDirection.left;
        }

        if(isGrounded)
        {
            //start doublejump
            doubleJump = doubleJumpValue; 
        }
        //when up is pressed turn on bools for triggering jumping and jump itself
        if (Keyboard.current.upArrowKey.wasPressedThisFrame) 
        {
           if(isGrounded)
            {
                jumpWasTriggered = true;
                if (coyoteCoroutine != null)
                {
                    StopCoroutine(coyoteCoroutine);
                    coyoteCoroutine = null;
                }
                isJumping = true;
            } else if(doubleJump > 0) //trigger jumping again
            {
                jumpWasTriggered = true;
                if (coyoteCoroutine != null)
                {
                    StopCoroutine(coyoteCoroutine);
                    coyoteCoroutine = null;
                }
                isJumping = true;
                //decrease jump value by 1
                doubleJump--;
            }
          
        
        }
        
       
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            dashTriggered = true;
            isDashing = true;
        }
        MovementUpdate(playerInput);
    }

    public void MovementUpdate(Vector2 playerInput)
    {
        //change the position of the rigidbody when movement update is run
        Vector2 rbVelocity = Rigidbody.linearVelocity;
        if (playerInput.x != 0)
        {
            //accelerate the player if the x position is changed in update
            rbVelocity += playerInput * acceleration * Time.deltaTime;
        }
        rbVelocity.y += gravity * Time.deltaTime;
        //a boolean for when jumping gets triggered that activates an increase in y value to create the jump
        if (jumpWasTriggered)
        {
            //increase the jump speed when jump is triggered
            rbVelocity.y = initialJumpSpeed;

            //disable boolean again to ensure it is not running constantly
            jumpWasTriggered = false;

        }
        //create a new if statement that ensures the terminal velocity is capped when the player attempts to surpass it
        if (rbVelocity.y < -terminalSpeed)
        {
            rbVelocity.y = -terminalSpeed;
        }

        //when is dashing is true run the dash update that accerlerates player w the coroutine 
        if (isDashing)
        {
            StartCoroutine(Dashing(playerInput, rbVelocity));
        }
        else
        {
            //when dashTriggered change the direction of the velocity
            if (dashTriggered)
            {
                if (facingDirection == FacingDirection.left)
                {
                    rbVelocity.x = -dashSpeed;
                }
                else
                {
                    rbVelocity.x = dashSpeed;
                }

                dashTriggered = false;
            }

            dashTime += Time.deltaTime;
            //stop dashing once dashTime is up
            if (dashTime > dashDuration)
            {
                //turn dashing off and reset timer
                isDashing = false;
                dashTime = 0f;
            }
        }
        Rigidbody.linearVelocity = rbVelocity;
    }

    
    IEnumerator Dashing(Vector2 playerInput, Vector2 rbVelocity)
    {
        if (playerInput.x != 0 && Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            rbVelocity.x += playerInput.x * acceleration * Time.deltaTime;
            Debug.Log("Dash is working");
        }
        yield return null;
        
    }
    public bool IsWalking(Vector2 playerInput)
    {
        //when x position is changed then change isWalking to true
        if (playerInput.x != 0) 
        { 
            return true; 
        } else
        {
            return false;
        }
    }
    public bool IsGrounded()
    {
        //createa a simple 2D raycast on the player to check for when the player touches the ground....
        bool areWeGroundedNow = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, groundMask);

        if (isGrounded && !areWeGroundedNow && !isJumping)
        {
            Debug.Log("Start the coyote time");
            coyoteCoroutine = StartCoroutine(CoyoteTimeUpdate());
        }

        if (!isGrounded && areWeGroundedNow)
        {
            isJumping = false;
            
        }

        isGrounded = areWeGroundedNow;


        return isGrounded;
    }
    //This coroutine will run for coyote time seconds
    IEnumerator CoyoteTimeUpdate()
    {
        
        yield return new WaitForSeconds(coyoteTime);
    }
    public FacingDirection GetFacingDirection()
    {
       
        return facingDirection;
       
            
    }
}
