using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class monstroMiscVisuals : MonoBehaviour
{
    //player ring
    public Color[] playerColors;
    public SpriteRenderer[] playerRingSpriteRenderers;
    public GameObject playerRing;
    public Transform groundCheck;
    public Quaternion angledGroundCheckRotation;
    private Animator playerRingAnimator;
    //public GameObject playerRingPrefab;
    private bool playerRingActive = true;
    private float lastYPosition;

    //effects
    public ParticleSystem jumpEffect;
    public ParticleSystem landEffect;
    public ParticleSystem runEffect;
    public ParticleSystem startRunEffect;
    public ParticleSystem burningEffect;
    public ParticleSystem electricEffect;
    public ParticleSystem fartEffect;
    public ParticleSystem danceEffect;
    public Animation discoBall;
    public ParticleSystem lostLimbEffect;
    public ParticleSystem destroyedMonsterEffect;
    public GameObject destroyedBrainBall;

    private void Awake()
    {
        playerRingAnimator = playerRing.GetComponent<Animator>();
    }

    private void LateUpdate()
    {
        if (playerRing != null)
        {
            RaycastHit detectedGroundPoint;

            if (Physics.Raycast(groundCheck.position, -groundCheck.up, out detectedGroundPoint, 30))
            {
                #region Player Ring Position
                if (Vector3.Distance(detectedGroundPoint.point, groundCheck.position) > 2)
                {
                    Vector3 normalizedPlayerPoint = new Vector3(detectedGroundPoint.point.x, detectedGroundPoint.point.y + 2f, detectedGroundPoint.point.z);
                    playerRing.transform.position = Vector3.Lerp(playerRing.transform.position, normalizedPlayerPoint, 0.4f);
                    lastYPosition = playerRing.transform.position.y;
                }
                else
                {
                    Vector3 normalizedPlayerPoint = new Vector3(detectedGroundPoint.point.x, detectedGroundPoint.point.y + 0.5f, detectedGroundPoint.point.z);
                    playerRing.transform.position = Vector3.Lerp(playerRing.transform.position, normalizedPlayerPoint, 0.4f);
                    lastYPosition = playerRing.transform.position.y;
                }
                #endregion

                #region Player Ring Slope Rotation
                if (detectedGroundPoint.collider.gameObject.layer == LayerMask.NameToLayer("Slope"))
                {
                    Quaternion slopeRotation = Quaternion.FromToRotation(playerRing.transform.up, detectedGroundPoint.normal) * playerRing.transform.rotation;
                    playerRing.transform.rotation = Quaternion.Slerp(playerRing.transform.rotation, slopeRotation, 0.35f);
                }
                else if (detectedGroundPoint.collider.gameObject.layer == LayerMask.NameToLayer("Ground"))
                {
                    playerRing.transform.localRotation = Quaternion.Slerp(playerRing.transform.localRotation, Quaternion.identity, 0.4f);
                }
                #endregion
            }
            else
            {
                playerRing.transform.position = Vector3.Lerp(playerRing.transform.position, new Vector3(playerRing.transform.position.x, lastYPosition, playerRing.transform.position.z), 0.4f);
                playerRing.transform.localRotation = Quaternion.Slerp(playerRing.transform.localRotation, Quaternion.identity, 0.4f);
            }
        }
    }

    public void generatePlayerRing()
    {
        //playerRing = Instantiate(playerRingPrefab);
        int playerNumber = this.GetComponent<monstroIndex>().playerIndex;

        for (int i = 0; i < playerRingSpriteRenderers.Length; i++)
        {
            playerRingSpriteRenderers[i].color = playerColors[playerNumber - 1];
        }

        hidePlayerRing();
    }

    public void hidePlayerRing()
    {
        playerRing.SetActive(false);
    }

    public void showPlayerRing()
    {
        playerRing.SetActive(true);
    }

    public void anglePlayerRing()
    {
        groundCheck.transform.localRotation = Quaternion.Slerp(groundCheck.transform.localRotation, angledGroundCheckRotation, 0.1f);
    }

    public void centerPlayerRing()
    {
        groundCheck.transform.localRotation = Quaternion.Slerp(groundCheck.transform.localRotation, Quaternion.identity, 0.1f);
    }

    private void resetTriggers()
    {
        playerRingAnimator.ForceResetTriggers();
    }

    public void startAttackAim(string attackType)
    {
        if(attackType == "physical")
        {
            physicalAttackAim();
        }
    }

    private void physicalAttackAim()
    {
        resetTriggers();
        playerRingAnimator.SetTrigger("Physical Aim");
    }

    public void endAttackAim()
    {
        resetTriggers();
        playerRingAnimator.SetTrigger("Attack");
    }

    public void playJumpEffect()
    {
        jumpEffect.Play();
    }

    public void playLandEffect()
    {
        landEffect.Play();
    }

    public void playRunEffect()
    {
        startRunEffect.Stop();
        runEffect.Play();
        startRunEffect.Play();
    }

    public void stopRunEffect()
    {
        runEffect.Stop();
    }

    public void playFireEffect()
    {
        burningEffect.Play();
    }

    public void stopFireEffect()
    {
        burningEffect.Stop();
    }

    public void playElectricEffect()
    {
        electricEffect.Play();
    }

    public void stopElectricEffect()
    {
        electricEffect.Stop();
    }

    public void playFartEffect()
    {
        fartEffect.Play();
    }

    public void playDanceEffect()
    {
        danceEffect.Play();
        discoBall.Play();
    }

    public void playLostLimbEffect()
    {
        lostLimbEffect.Play();
    }

    public void playDestroyedMonsterEffect()
    {
        destroyedMonsterEffect.Play();
        StartCoroutine(brainBallVisualDelay());
    }

    IEnumerator brainBallVisualDelay()
    {
        yield return new WaitForSecondsRealtime(1.5f);
        destroyedBrainBall.SetActive(true);
    }
}
