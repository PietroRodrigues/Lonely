using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Motor
{
    private GameObject elice;
    FisicaAviao ControlAviao;
    public Motor(GameObject elice, FisicaAviao fisicaControl){

        this.elice = elice;      
        this.ControlAviao = fisicaControl;

    }

    public void GiraElice(float speed)
    {
        float potencia = 0;

        if (speed > 0)
            potencia = speed;
        else if(speed > 50) 
            potencia = 50;
      
        elice.transform.Rotate(0, potencia, 0);

    }
}
