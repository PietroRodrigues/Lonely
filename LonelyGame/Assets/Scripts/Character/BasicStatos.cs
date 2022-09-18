using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicStatos
{   
    public bool inControler;
    public bool pilotandoVeiculo = false;
    public GameObject veiculo;
    public GameObject character = null;
    public float hp;
    public float shild;
    public float hpMax;
    public float shildMax;
    public float sp;
    public float spMax;
    public float speed;
    public float sprintSpeed;
    public bool isGrounded;
    public bool armado;
    public Inventario inventario;

    public BasicStatos(GameObject character, float hp,float shild , float sp, Inventario inventario){

        this.hp = hp;
        this.shild = shild;
        this.hpMax = hp;
        this.shildMax = shild;
        this.sp = sp;
        this.spMax = sp;
        this.character = character;
        this.speed = 0;
        this.sprintSpeed = speed * 2;
        this.isGrounded = false;
        this.armado = false;
        this.inventario = inventario;     
        
    }

    public StatosVeiculo statosVeiculo{

        get{
            if(veiculo != null){
                return veiculo.GetComponent<StatosVeiculo>();
            }else{
                return null;
            }
        }

    }

}
