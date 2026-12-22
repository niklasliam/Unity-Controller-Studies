using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

//If object doesn't already have a rigidbody, assign one
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    private const string OutOfMap = "Out of map!";
    [SerializeField] private float speed = 5f;

    [SerializeField] private float jumpPower = 5f;

    [SerializeField] private Rigidbody rb = null;

    [SerializeField] private bool isGrounded = true;

    private bool isPaused;

    //Current move direction 
    Vector3 moveDirection;

    //Using the input system
    NewControls InputMove = null;
    NewControls InputJump = null;

    //Start point to respawn player to
    [SerializeField] private Transform startPoint;

    void Awake()
    {
        //To hide the mouse cursor
        Cursor.visible = false;

        //Gets rigidbody from object
        rb = GetComponent<Rigidbody>();
    }

    //The OnEnable and OnDisable methods with the contents were shown to me by Marcus
    void OnEnable()
    {
        //Will initialize the input system for movement
        InputMove = new();
        InputMove.Enable();
        InputMove.Player.Movement.performed += Movement;
        InputMove.Player.Movement.canceled += Movement;

        //Will initialize the input system for jumping
        InputJump = new();
        InputJump.Enable();
        InputJump.Player.Jump.performed += Jump;
        InputJump.Player.Jump.canceled += Jump;
    }

    void OnDisable()
    {
        //Will deactivate the input system for movement
        InputMove.Player.Movement.canceled -= Movement;
        InputMove.Player.Movement.performed -= Movement;
        InputMove.Disable();

        //Will deactivate the input system for jump
        InputJump.Player.Jump.canceled -= Jump;
        InputJump.Player.Jump.performed -= Jump;
        InputJump.Disable();
    }

    void Update()
    {
        //Respawn Player if necessary
        Respawn();

        UpdatePlayerMovement();    
    }

    /// <summary>
    /// Is responsible for the movement input.
    /// </summary>
    /// <param name="context">context for the movement action</param>
    void Movement(InputAction.CallbackContext context)
    {
        //When input stops, moving direction will be set to 0
        if (context.canceled)
        {
            moveDirection = Vector3.zero;
            return;
        }

        //Gets the input and will calculate the movin direction based on that
        Vector2 inputVector = context.ReadValue<Vector2>();
        moveDirection = new Vector3(inputVector.x, 0, inputVector.y) * speed;
    }
    
    void UpdatePlayerMovement()
    {
        //Will stop horizontal movement, when no direction input is given
        if (moveDirection == Vector3.zero)
        {
            rb.velocity = new Vector3(0, rb.velocity.y, 0);
            return;
        }

        //Will adjust movement direction with camera
        Vector3 camera = Quaternion.Euler(0, Camera.main.transform.eulerAngles.y, 0) * moveDirection;

        //Will update the speed of the rigidbody
        Vector3 velocity = new Vector3(camera.x, rb.velocity.y, camera.z);
        rb.velocity = velocity;
    }

    /// <summary>
    /// Is responsible for the jump input
    /// </summary>
    /// <param name="context">context for the jump action</param>
    void Jump(InputAction.CallbackContext context)
    {
        //When the pause menu is active, deactivate the jump
        if (isPaused)
        {
            return;
        }

        //To check if the player is grounded 
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f);

        //When jump is pressed and the Player is grounded, jump will be performed
        if (context.performed && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
        }
    }

    //To update pause state of the player movement script
    public void CheckPause(bool pause)
    {
        isPaused = pause;
    }

    /// <summary>
    /// Is responsible for respawning the player back to the set start point.
    /// </summary>
    void Respawn()
    {
        //When the position of the player has the height -10
        //start respawning process
        if (transform.position.y < -10)
        {
            Debug.Log(OutOfMap);
            
            //Stop movement
            rb.velocity = Vector3.zero;

            //Stop roatation
            rb.angularVelocity = Vector3.zero; 
            
            //transforms the player position
            transform.position = startPoint.position;
        }
    }
}