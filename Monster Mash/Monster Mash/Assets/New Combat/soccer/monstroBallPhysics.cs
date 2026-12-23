using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class monstroBallPhysics : MonoBehaviour
{
    public Rigidbody ballPhysics;
    public Transform ballSpawnPoint;
    private float attackForce = 0;
    private float lightAttackForce = 100;
    private float heavyAttackForce = 200;

    private void OnEnable()
    {
        respawnBall();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Hitbox")
        {
            monstroHitBox incomingHitbox = other.gameObject.GetComponent<monstroHitBox>();

            if (incomingHitbox.isHeavy)
            {
                attackForce = heavyAttackForce;
            }
            else
            {
                attackForce = lightAttackForce;
            }

            if (ballPhysics != null)
            {

                if (incomingHitbox.currentlyAttackingPart.lightAttackTypeDropDown.ToString() == "projectile")
                {
                    Vector3 forceDirection = transform.position - other.gameObject.transform.position;
                    forceDirection.y = 0;
                    forceDirection.Normalize();

                    ballPhysics.AddForceAtPosition(forceDirection * attackForce, transform.position, ForceMode.Impulse);
                }
                else //we should infer that the player wants to send the ball based on their own forward direction
                {
                    Vector3 forceDirection = -incomingHitbox.transform.forward;
                    forceDirection.y = 0;
                    forceDirection.Normalize();

                    ballPhysics.AddForceAtPosition(forceDirection * attackForce, transform.position, ForceMode.Impulse);
                }
            }
        }
    }

    public void respawnBall()
    {
        ballPhysics.velocity = Vector3.zero;
        ballPhysics.angularVelocity = Vector3.zero;
        transform.position = ballSpawnPoint.position;
    }
}
