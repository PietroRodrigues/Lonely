using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collisores : MonoBehaviour
{
    public FisicaAviao fisica;
    
    void OnCollisionEnter(Collision collision)
    {
         if (!collision.collider.isTrigger)
        { 
            if (collision.relativeVelocity.magnitude > 70){
            
            }
        }
    }

}
