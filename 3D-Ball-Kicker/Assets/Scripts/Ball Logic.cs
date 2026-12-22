using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//If object doesn't already have a rigidbody, assign one
[RequireComponent(typeof(Rigidbody))]
public class BallLogic : MonoBehaviour
{
    [SerializeField] private Transform startPoint;

    private string ObstacleTag = "Obstacle";
    private string FlagTag = "Flag";

    [SerializeField] private AudioSource audioSourcePop;

    [SerializeField] private AudioSource audioSourceVictory;

    /// <summary>
    /// Is responsible for checking if the object that this script 
    /// is attached to, touches another object, wich has either 
    /// the "Flag" or the "Obstacle" tag attached to it. 
    /// And if that is the case, it will react accordingly.
    /// </summary>
    /// <param name="collision">to determine collision of two game objects</param>
    void OnCollisionEnter(Collision collision)
    {
        //When touching an obstacle tagged object, there will be a pop sound and the ball will respawn
        if (collision.gameObject.CompareTag(ObstacleTag))
        {
            audioSourcePop.Play();

            //Will initiate the ball to respawn
            RespawnBall();
        }

        //When touching a flag tagged object, the victory sound will play
        else if (collision.gameObject.CompareTag(FlagTag))
        {
            audioSourceVictory.Play();
        }
    }

    /// <summary>
    /// Is responsible for the respawn logic for the ball, 
    /// should it touch an obstacle. 
    /// </summary>
    void RespawnBall()
    {
        //Will look for the rigidbody of the ball object
        Rigidbody rb = GetComponent<Rigidbody>();

        //Will happen if a rigidbody is available
        if (rb != null)
        {
            //Will stop movement so ball will be motionless when respawning
            rb.velocity = Vector3.zero;

            //Will stop rotation so ball will be motionless when respawning
            rb.angularVelocity = Vector3.zero; 
        }
        //Will put the ball to the start point
        transform.position = startPoint.position;
    }
}
