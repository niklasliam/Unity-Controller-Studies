using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.VisualScripting;
using UnityEngine;

//Won't crash if there is no rigidbody
[RequireComponent(typeof(Rigidbody2D))]

/// <summary>
/// This class is responsible,
/// for the player movement logic.
/// </summary>
public class NewBehaviourScript : MonoBehaviour
{
    [SerializeField] private float speed = 5f; 

    [SerializeField] private float jumpPower = 5f; 

    //Double jump can be truned on and off
    [SerializeField] private bool enableDoubleJump = true; 

    [SerializeField] private Rigidbody2D rb = null;

    private float horizontalInput = 0f;

    //The movement input will be saved as a 2D vector
    Vector2 moveInput = Vector2.zero;

    bool isJumping = false; 
    bool canDoubleJump = false; 

    //To initialize audio
    [SerializeField] private AudioSource audioSource;

    /// <summary>
    /// Marcus showed me this way, to check if the rigidbody 
    /// was assigned and if it wasn't to get it automatically.
    /// </summary>
    private void Awake()
    {
        if (rb.IsUnityNull()) rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        GetPlayerInput();
        ChangeSprite();   
        Jump();
        CheckGrounded(); 
    }

    /// <summary>
    /// Indepandant from frames and fitting for
    /// physical movement calculations.
    /// </summary>
    void FixedUpdate()
    {
        Move();
    }


    /// <summary>
    /// Will catch the horizontal input of the player.
    /// </summary>
    private void GetPlayerInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
    }

    /// <summary>
    /// Sets the speed of the Player.
    /// </summary>
    private void Move()
    {
        //Only horizontal movement will be affected by input
        rb.velocity = new Vector2(horizontalInput * speed * Time.deltaTime, rb.velocity.y);
    }

    /// <summary>
    /// Is responsible for changing the sprites,
    /// when Player changes direction.
    /// </summary>
    private void ChangeSprite()
    {
        //If the player moves to the right, it's the default animation
        if (horizontalInput > 0)
        {
            transform.localScale = Vector2.one; 
        }

        //If the player moves to the left, the animation is mirrored
        else if (horizontalInput < 0)
        {
            transform.localScale = new Vector2(-1, 1); 
        }
    }

    /// <summary>
    /// The jump and double jump are initialized here.
    /// </summary>
    private void Jump()
    {
        //Logic for jump
        if (Input.GetKeyDown(KeyCode.Space) && !isJumping)
        {
            //Inatntly adds a power force, to make the player move up (jump)
            rb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);

            //Plays audio when jumping
            audioSource.Play();

            //Can't jump again if already jumping
            isJumping = true;

            //Double jump can be disabled in inspector
            canDoubleJump = enableDoubleJump; 
        }
        //Logic for double jump
        else if (Input.GetKeyDown(KeyCode.Space) && canDoubleJump)
        {
            //Sets the y velocity to 0, so the jump forces won't just add up
            rb.velocity = new Vector2(rb.velocity.x, 0); 

            //Plays audio when jumping
            audioSource.Play();

            //Inatntly adds a second power force, to make the player move up (double-jump)
            rb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);

            //Can't double-jump again if already double-jumping
            canDoubleJump = false; 
        }
    }

    /// <summary>
    /// Will establish if the player is touching the ground,
    /// by checking the vertical velocity. If the player has landed,
    /// the jumps will enable again.
    /// </summary>
    private void CheckGrounded()
    {
        // Will check if Player has landed by checking if the y veloctiy is approximately 0
        if (Mathf.Approximately(rb.velocity.y, 0))
        {
            isJumping = false; 
            canDoubleJump = false; 
        }
    }
}