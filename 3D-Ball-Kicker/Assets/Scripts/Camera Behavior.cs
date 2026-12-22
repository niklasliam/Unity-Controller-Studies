using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// This script is responible for the camera logic.
/// The following code was created with the help
/// of the OVL "Spielmechaniken - Chapter 1 - Morgens"
/// </summary>
public class CameraBehavior : MonoBehaviour
{
    //Sensetivity for mouse 
    [SerializeField] private float mouseSensitivity = 90f;

    //Sensitivity for controller
    [SerializeField] private float controllerSensitivity = 180f;
    

    //Using the input system
    private PlayerControls cameraInput;

    //Will catch the movement of the camera
    private InputAction lookAround;

    //Responsible for camera rotation
    Vector3 eulerAngles;
     

    void Awake()
    {
        //Initializes the controls of the input system
        cameraInput = new PlayerControls();

        //Will save the "Look" action from the action map
        lookAround = cameraInput.Player.Look;
    }

    // Will activate lookAround, when scirpt is active. 
    void OnEnable()
    {
        lookAround.Enable();
    }

    // Will deactivate lookAround, when scirpt is inactive. 
    void OnDisable()
    {
        lookAround.Disable();
    }

    void Update()
    {
       ControlCamera();
    }

    /// <summary>
    /// Is responsible for the movement of the camera.
    /// </summary>
    void ControlCamera()
    {
        Vector2 lookInput = lookAround.ReadValue<Vector2>();

        //The condition for this if statement was created using "Perplexity AI" https://www.perplexity.ai/
        //This is used to differentiate between mouse and controller input.
        if (Mouse.current.delta.ReadValue().magnitude > 0)
        {
            //Mouse input
            eulerAngles.x -= lookInput.y * mouseSensitivity * Time.deltaTime;
            eulerAngles.y += lookInput.x * mouseSensitivity * Time.deltaTime;
        }
        else
        {
            //Controller input
            eulerAngles.x -= lookInput.y * controllerSensitivity * Time.deltaTime;
            eulerAngles.y += lookInput.x * controllerSensitivity * Time.deltaTime;
        }
        //Responsible for limiting the camera movement
        eulerAngles.x = Mathf.Clamp(eulerAngles.x, -90f, 90f);

        //Will use the rotation for the camera
        transform.eulerAngles = eulerAngles;
    }
}
