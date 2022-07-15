using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamOrbitOBJ : MonoBehaviour
{   
    [SerializeField]
    Transform cam;
    [SerializeField]
    Transform alvo;
    [SerializeField]
    float alturaFoco;

    // Update is called once per frame
    void Update()
    {
        transform.position = alvo.position;

        transform.Rotate(0,0.1f,0);

        cam.LookAt(new Vector3(alvo.position.x,alvo.position.y + alturaFoco,alvo.position.z),Vector3.up);
    }
}
