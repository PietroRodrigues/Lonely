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
    public int bullet1;
    public int bullet2;
    public int item;
    public bool isGrounded;
    public bool armado;


    public BasicStatos(GameObject character, float hp,float shild , float sp, int  bullet1, int  bullet2 , int  item){

        this.hp = hp;
        this.shild = shild;
        this.hpMax = hp;
        this.shildMax = shild;
        this.sp = sp;
        this.spMax = sp;
        this.character = character;
        this.speed = 0;
        this.sprintSpeed = speed * 2;
        this.bullet1 = bullet1;
        this.bullet2 = bullet2;
        this.item = item;
        this.isGrounded = false;
        this.armado = false;


    }

}
