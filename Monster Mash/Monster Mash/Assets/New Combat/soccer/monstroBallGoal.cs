using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class monstroBallGoal : MonoBehaviour
{
    public GameObject ball;
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Ball")
        {
            //add points to some sort of soccer manager regarding which goal was triggered
            StartCoroutine(goalSequence());
        }
    }

    IEnumerator goalSequence()
    {
        ball.SetActive(false);
        yield return new WaitForSeconds(2);
        ball.SetActive(true);

    }
}
