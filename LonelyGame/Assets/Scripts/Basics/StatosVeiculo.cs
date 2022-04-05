using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatosVeiculo
{
    public float hp;
    public float shild;
    public float hpMax;
    public float shildMax;

    public int bullets;
    public int bombs;
    public bool inService;

   public StatosVeiculo(float hp,float shild, int bullets, int bombs)
    {
        this.hp = hp;
        this.hpMax = hp;
        this.shildMax = shild;
        this.shild = shild;
        this.bullets = bullets;
        this.bombs = bombs;
    }
}
