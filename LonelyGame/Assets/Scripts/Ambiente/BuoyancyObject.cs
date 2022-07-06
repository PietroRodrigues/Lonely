using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuoyancyObject : MonoBehaviour
{

    public bool underWater;
    public float difference; 

    [SerializeField] Transform[] floates;

    [SerializeField] float underWaterDrag = 3f;
    [SerializeField] float underWaterAngularDrag = 1f;
    [SerializeField] float airDrag = 0f;
    [SerializeField] float airAngularDrag = 0.5f;
    [SerializeField] public float floatingPower = 15f;
    
    OceanManager oceanManager;
    Rigidbody rb;

    int floatesUnderWater;

    private void Start() {
        
        rb = GetComponent<Rigidbody>();
        oceanManager = FindObjectOfType<OceanManager>();  

        AttStatesRB();
    }

    private void FixedUpdate() {

        floatesUnderWater = 0;
        for (int i = 0; i < floates.Length; i++)
        {          
            difference = floates[i].position.y - oceanManager.waterHeightAtPosition(floates[i].position);

            if(difference < -1){
                
                rb.AddForceAtPosition(Vector3.up * floatingPower * Mathf.Abs(difference), floates[i].position, ForceMode.Force);
                floatesUnderWater  += 1;
                
                if(!underWater){
                    underWater = true;
                    SwithcState(true);
                    
                }
            }

        }

        if(underWater && floatesUnderWater == 0){
            underWater = false;
            SwithcState(false);
        }       
    }

    void SwithcState(bool isUnderWater){

        if(isUnderWater){          
            rb.drag = underWaterDrag;
            rb.angularDrag = underWaterAngularDrag;
        }else{
            rb.drag = airDrag;
            rb.angularDrag = airAngularDrag;
        }

    }

    void AttStatesRB(){

        airDrag = rb.drag;
        airAngularDrag = rb.angularDrag;
        underWaterDrag = rb.drag * 5;
        underWaterAngularDrag = rb.angularDrag * 5f;

    }

}
