using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class monstroAttackHandler : MonoBehaviour
{
    public monstroHitBox myPhysicalAttackHitBox;
    private monstroLocomotion myLocomotion;
    private monstroPart currentlyAttackingPart;

    private void Awake()
    {
        myLocomotion = this.GetComponent<monstroLocomotion>();
    }

    public void startAttackColliders(monstroPart attackingPart, bool attackMarkedHeavy)
    {
        //separate info about what part is attacking and if its heavy or light
        currentlyAttackingPart = attackingPart;

        if (attackMarkedHeavy)
        {
            StartCoroutine(attackVisualDelay(attackingPart.heavyAttackTypeDropDown.ToString(), attackMarkedHeavy));

        }
        else
        {
            StartCoroutine(attackVisualDelay(attackingPart.lightAttackTypeDropDown.ToString(), attackMarkedHeavy));
        }
    }

    IEnumerator attackVisualDelay(string attackType, bool attackMarkedHeavy) //this is a quick delay for making sure the colliders pop out to match the animation timing
    {
        yield return new WaitForSeconds(0.1f);

        if(attackType == "physical")
        {
            myPhysicalAttackHitBox.currentlyAttackingPart = currentlyAttackingPart;
            myPhysicalAttackHitBox.isHeavy = attackMarkedHeavy;
            myPhysicalAttackHitBox.gameObject.SetActive(true);
        }

        if(attackType == "projectile")
        {

        }
    }

    public void endAttackColliders()
    {
        myPhysicalAttackHitBox.gameObject.SetActive(false);
        //projectiles will be self governed
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Hurtbox")
        {
            myLocomotion.cancelAttackMovement();
            print("attack movement canceled");
        }
    }
}
