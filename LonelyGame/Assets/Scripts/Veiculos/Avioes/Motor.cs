using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Motor
{
    float giro;

    private GameObject elice;
    FisicaAviao ControlAviao;
    public Motor(GameObject elice, FisicaAviao fisicaControl){

        this.elice = elice;      
        this.ControlAviao = fisicaControl;

    }

    public void GiraElice(float speed)
    {
        giro = speed/2;
              
        elice.transform.Rotate(0, giro, 0);

    }
}
