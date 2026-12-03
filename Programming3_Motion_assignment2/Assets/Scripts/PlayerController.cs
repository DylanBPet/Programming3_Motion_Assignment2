using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;

    public float maxSpeed;
    public float timeToMaxSpeed;
    float acceleration;

    //scripts
    public PlayerVisuals visualsScript;

    public float maxHeight;
    public float maxAirTime;

    float gravity;
    float initialJumpVelocity;

    public GameObject playerVisuals;

    bool jumpTrigger;

    public float timetoDecelerate;
    float deceleration;

    bool playerMovingRight = false;
    bool playerMovingLeft = false;

    private bool sprinting = false;
    private bool canSprint = false;
    public float maxSprintSpeed;
    public float timeToMaxSprint;
    private float sprintAcceleration;

    public float terminalVelocity;
    public enum FacingDirection
    {
        left, right
    }

    public enum MoveState
    {
        left, right
    }
    private MoveState currentMoveState = MoveState.right;
    private bool isDashing = false;

    public float dashTime;
    public float dashSpeed;

    private Vector2 lastFrameVelocity;

    public bool canSuperJump = false;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //acceleration
        acceleration = maxSpeed / timeToMaxSpeed;

        //deceleration
        deceleration = maxSpeed / timetoDecelerate;

        //jumping equations
        gravity = -2 * maxHeight / (maxAirTime * maxAirTime);
        initialJumpVelocity = 2 * maxHeight / maxAirTime;

        //Sprint Speed
        sprintAcceleration = maxSprintSpeed / timeToMaxSprint;
    }

    // Update is called once per frame
    void Update()
    {
        //The input from the player needs to be determined and then passed in the to the MovementUpdate which should
        //manage the actual movement of the character.
        
        if (!isDashing)
        {
            if (Keyboard.current.dKey.isPressed)
            {
                playerMovingRight = true;
                //playerInput.x += 1f;

                //visual Script Handler
                visualsScript.playerIsWalking = true;
                visualsScript.bodyRenderer.flipX = false;
                currentMoveState = MoveState.right;
            }
            else if (Keyboard.current.dKey.wasReleasedThisFrame)
            {
                playerMovingRight = false;
                currentMoveState = MoveState.right;
            }

            if (Keyboard.current.aKey.isPressed)
            {
                playerMovingLeft = true;
                //playerInput.x -= 1f;

                //visual Script Handler
                visualsScript.playerIsWalking = true;
                visualsScript.bodyRenderer.flipX = true;
                currentMoveState = MoveState.left;
            }
            else if (Keyboard.current.aKey.wasReleasedThisFrame)
            {
                playerMovingLeft = false;
                currentMoveState = MoveState.left;
            }

            if (Keyboard.current.spaceKey.wasPressedThisFrame && visualsScript.touchingGround == true)
            {
                jumpTrigger = true;
                visualsScript.touchingGround = false;

                canSuperJump = true;
            }


            if (Mouse.current.rightButton.wasPressedThisFrame && canSuperJump == true)
            {
                StartCoroutine(SuperJump());
            }

            if (Keyboard.current.ctrlKey.wasPressedThisFrame && isDashing == false)
            {
                StartCoroutine(PlayerDashing());
                isDashing = true;
            }

            if (Keyboard.current.shiftKey.wasPressedThisFrame && canSprint == true)
            {
                sprinting = true;
            }
        }
    }

    void FixedUpdate()
    {
        if (!isDashing)
        {
            Vector2 playerInput = new Vector2();
            MovementUpdate(playerInput);
        }
        else
        {
            
        }
    
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        Vector2 newVelocity = rb.linearVelocity;

        //applying gravity
        newVelocity.y += gravity * Time.deltaTime;

        newVelocity.y = Mathf.Clamp(newVelocity.y, -terminalVelocity, terminalVelocity);

        if (sprinting == false)
        {
            if (playerMovingRight == true)
            {
                playerInput.x = 1;
                //accelerate
                newVelocity += playerInput * acceleration * Time.deltaTime;

                if (newVelocity.x > maxSpeed || newVelocity.x < -maxSpeed)
                {
                    canSprint = true;
                }

                newVelocity.x = Mathf.Clamp(newVelocity.x, -maxSpeed, maxSpeed);

            }
            else if(playerMovingLeft == true)
            {
                playerInput.x = -1;
                //newVelocity
                //accelerate
                newVelocity += playerInput * acceleration * Time.deltaTime;
                
                if (newVelocity.x > maxSpeed || newVelocity.x < -maxSpeed)
                {
                    canSprint = true;
                }

                newVelocity.x = Mathf.Clamp(newVelocity.x, -maxSpeed, maxSpeed);
            }
            else
            {
                //decelerate

                //this works when x is positive, not when x is negative
                newVelocity.x -= Mathf.Sign(newVelocity.x) * deceleration * Time.deltaTime;
                if (newVelocity.x < 0.8f && newVelocity.x > -0.8f)
                {
                    newVelocity.x = 0;
                }
            }
        }
        else
        {
            if (playerMovingRight == true)
            {
                playerInput.x = 1;
                //accelerate
                newVelocity += playerInput * sprintAcceleration * Time.deltaTime;

                newVelocity.x = Mathf.Clamp(newVelocity.x, -maxSprintSpeed, maxSprintSpeed);

            }
            else if (playerMovingLeft == true)
            {
                playerInput.x = -1;
                //newVelocity
                //accelerate
                newVelocity += playerInput * sprintAcceleration * Time.deltaTime;

                newVelocity.x = Mathf.Clamp(newVelocity.x, -maxSprintSpeed, maxSprintSpeed);
            }
            else
            {
                //decelerate

                //this works when x is positive, not when x is negative
                newVelocity.x -= Mathf.Sign(newVelocity.x) * deceleration * Time.deltaTime;
                if (newVelocity.x < 0.8f && newVelocity.x > -0.8f)
                {
                    newVelocity.x = 0;
                }
            }
        }


        if (jumpTrigger == true)
        {
            newVelocity.y = initialJumpVelocity;
            jumpTrigger = false;
        }
        
        rb.linearVelocity = newVelocity;
        lastFrameVelocity = rb.linearVelocity;

    }

   public IEnumerator PlayerDashing()
   {
        Debug.Log("player has dashed");
        float t = 0;
        while (t < dashTime)
        {
            t+= Time.deltaTime;
            if (currentMoveState == MoveState.left)
            {
                rb.linearVelocity += new Vector2(-dashSpeed, 0);
            }
            else if (currentMoveState == MoveState.right)
            {
                rb.linearVelocity += new Vector2(dashSpeed, 0);
            }
            yield return null;
        }
        Debug.Log("player dash ended");
        isDashing = false;
        rb.linearVelocity = lastFrameVelocity;

   }

    public IEnumerator SuperJump()
    {

        //set canSuperJump to false
        canSuperJump = false;

        //get mouse pos
        Vector3 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldMousePos = Camera.main.ScreenToWorldPoint(mousePos);

        //get players velocity.y
        float playerCurrentFallVelocity = rb.linearVelocity.y;

        

        float t = 0;
        //holds the player for an amount of seconds
        while (t < 2)
        {
            t += Time.deltaTime;

            //stop player fall
            rb.linearVelocity = Vector3.zero;

            yield return null;
        }

        //launches the player towards mousePos
        Vector2 direction = worldMousePos - transform.position;
        
        //the multiplication will be for the time held (up to a max time)
        rb.AddForce(direction.normalized * 20, ForceMode2D.Impulse);
    }



    public bool IsWalking()
    {
        return false;
    }
    public bool IsGrounded()
    {
        return true;
    }

    public FacingDirection GetFacingDirection()
    {
       
            return FacingDirection.right;
      

       

    }

}
