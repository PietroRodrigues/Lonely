using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlapsScript
{
    private Transform[] flapsTraz = new Transform[2];
    private Transform[] flapsFront = new Transform[2];
    private Transform flapRabeta;
    private WheelCollider rodaTraz;

    public FlapsScript(Transform[] flapsTraz, Transform[] flapsFront, Transform flapRabeta)
    {      
        this.flapsTraz = flapsTraz;
        this.flapsFront = flapsFront;
        this.flapRabeta = flapRabeta;
        this.rodaTraz = flapRabeta.GetChild(0).gameObject.GetComponent<WheelCollider>();
        
    }

    public void FlapsControler(float pitch, float yaw, float roll)
    {
        // Sobe Dece Aviao
        flapsTraz[0].transform.localRotation = Quaternion.Lerp(flapsTraz[0].transform.localRotation, Quaternion.Euler(pitch * -30, flapsTraz[0].transform.localRotation.y, flapsTraz[0].transform.localRotation.z), Time.deltaTime * 10);
        flapsTraz[1].transform.localRotation = Quaternion.Lerp(flapsTraz[1].transform.localRotation, Quaternion.Euler(pitch * -30, flapsTraz[1].transform.localRotation.y, flapsTraz[1].transform.localRotation.z), Time.deltaTime * 10);

        //Rotaciona no proprio eixo o Aviao
        flapsFront[0].transform.localRotation = Quaternion.Lerp(flapsFront[0].transform.localRotation, Quaternion.Euler(roll * 30, flapsFront[0].transform.localRotation.y, flapsFront[0].transform.localRotation.z), Time.deltaTime * 10);
        flapsFront[1].transform.localRotation = Quaternion.Lerp(flapsFront[1].transform.localRotation, Quaternion.Euler(roll * -30, flapsFront[0].transform.localRotation.y, flapsFront[1].transform.localRotation.z), Time.deltaTime * 10);

        //Direciona o aviao
         flapRabeta.transform.localRotation = Quaternion.Lerp(flapRabeta.transform.localRotation, Quaternion.Euler(flapRabeta.transform.localRotation.x, flapRabeta.transform.localRotation.y, yaw * -30), Time.deltaTime * 10);
         rodaTraz.steerAngle = Mathf.Lerp(rodaTraz.steerAngle, yaw * -30, Time.deltaTime * 10);


    }
}
