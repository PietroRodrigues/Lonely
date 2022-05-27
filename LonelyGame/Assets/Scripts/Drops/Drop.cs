using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Drop : MonoBehaviour
{
    Rigidbody rb;
    public enum TipoItem { ArmaPesada, ArmaMedia, ArmaLeve, ArmaArremeco, Kits}
    public TipoItem tipoItem;

    public GameObject armaAsset;

    public int bullets;

    private void Start() {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate() {
        
        RaycastHit hit;
        Ray ray = new Ray(transform.position,-transform.up);

        bool see = Physics.Raycast(ray.origin, ray.direction,out hit, 1,1,QueryTriggerInteraction.Collide);

        if(see)
            rb.Sleep();
        else
            rb.WakeUp();

    }
}
