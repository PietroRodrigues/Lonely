using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hangar : MonoBehaviour
{
    bool abreFexa = false;

    [SerializeField] Transform[] porta;
    [SerializeField] Transform[] posAberta;
    Vector3[] StartPosPorta;

    private void Start() {

        StartPosPorta = new Vector3[porta.Length];

        for (int i = 0; i < porta.Length; i++)
        {       
            StartPosPorta[i] = porta[i].position;
        }
    }

    private void Update() {
        if(abreFexa){
            for (int i = 0; i < porta.Length; i++)
            {  
                porta[i].position = Vector3.MoveTowards(porta[i].position,posAberta[i].position, 5 * Time.deltaTime);
            }
        }else{
            for (int i = 0; i < porta.Length; i++)
            {       
                porta[i].position = Vector3.MoveTowards(porta[i].position,StartPosPorta[i], 5 * Time.deltaTime);
            }
        }
    }

    private void OnTriggerEnter(Collider other){
        
        if(!other.isTrigger){
           if(other.GetComponentInParent<CharacterScript>() != null || other.GetComponentInParent<AviaoControl>() != null && other.GetComponentInParent<AviaoControl>().statos.inService == true){
                abreFexa = true;
            }
        }
    }
    
    private void OnTriggerExit(Collider other) {
         
        if(!other.isTrigger){
            if(other.GetComponentInParent<CharacterScript>() != null || other.GetComponentInParent<AviaoControl>() != null && other.GetComponentInParent<AviaoControl>().statos.inService == true){
                abreFexa = false;
            }
        }

    }

}
