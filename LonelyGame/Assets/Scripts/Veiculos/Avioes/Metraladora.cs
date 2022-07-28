using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Metraladora
{
    private Transform[] metralhadoras;
    GameObject[,] ammomBox;
    ParticleSystem[] fire;
    Tempo tempo = new Tempo();
    int bulletsInBox = 0;
    float speedBody = 0;

    public Metraladora(Transform[] metralhadoras, GameObject bullet, int bulletsInBox)
    {
        this.metralhadoras = metralhadoras;
        this.bulletsInBox = bulletsInBox;

        fire = new ParticleSystem[this.metralhadoras.Length];

        ammomBox = new GameObject[this.metralhadoras.Length, bulletsInBox];

        for (int i = 0; i < this.metralhadoras.Length; i++)
        {
            fire[i] = metralhadoras[i].Find("Particle").GetComponent<ParticleSystem>();            

            for (int y = 0; y < ammomBox.GetLength(1); y++)
            {
                Transform cxBalas = metralhadoras[i].Find("AmonBox");
                GameObject bala = GameObject.Instantiate(bullet);
                bala.name = (y+1).ToString();              
                bala.transform.SetParent(cxBalas);
                bala.GetComponent<Bullet>().gumOringem = cxBalas;
                bala.transform.localPosition = cxBalas.localPosition;
                bala.transform.localRotation = cxBalas.localRotation;
                ammomBox[i, y] = bala;
               
            }
        }
    }

    public void SpeedBody(float speed)
    {
        speedBody = speed;
    }

    public void Ponto50(bool atack , StatosVeiculo statos, bool underWater)
    {  
        if (!underWater){    
            if (statos.bullets > 0){       
                if(atack){       
                    AnimationStart();
                    if (tempo.CronometroPorMileseg(100)){
                        FireBullet();
                        statos.bullets -= 2;             

                    }                
                }else{
                    AnimationStop();
                }
            }
            else{
                AnimationStop();
                statos.bullets = 0;
            }
        }
        
    }

    void FireBullet()
    {           
        for (int i = 0; i < metralhadoras.Length; i++)
        {
            if(metralhadoras[i].GetChild(0).childCount != 0){                
                GameObject bullet = metralhadoras[i].GetChild(0).transform.GetChild(0).gameObject;
                
                if (!bullet.activeSelf)
                {                  
                    bullet.GetComponent<Rigidbody>().velocity = bullet.transform.forward * (speedBody + 500);
                    bullet.GetComponent<TrailRenderer>().enabled = true;                    
                    bullet.SetActive(true);
                    bullet.transform.SetParent(null);

                }
            }
        }      
    }

    public void bulletReturn(Vector3 posAviao)
    {
        for (int i = 0; i < ammomBox.GetLength(0); i++)
        {
            for (int y = 0; y < ammomBox.GetLength(1); y++)
            {
                GameObject bullet = ammomBox[i, y];
                if (bullet.activeSelf)
                {
                    if (Vector3.Distance(bullet.transform.position, posAviao) > 400)
                    {
                        bullet.GetComponent<Bullet>().BulletOrigen();
                        y = bulletsInBox;
                    }
                }
            }
        }
    }
    
    void AnimationStart()
    {
        for (int i = 0; i < fire.Length; i++)
        {
            if (!fire[i].isPlaying || !fire[i].transform.GetChild(0).GetComponent<ParticleSystem>().isPlaying)
            {
                fire[i].Play();
                fire[i].transform.GetChild(0).GetComponent<ParticleSystem>().Play();
            }
        }
      
    }

    public void AnimationStop()
    {          
        for (int i = 0; i < fire.Length; i++)
        {
            if (fire[i].isPlaying || fire[i].transform.GetChild(0).GetComponent<ParticleSystem>().isPlaying)
            {
                fire[i].Stop();
                fire[i].transform.GetChild(0).GetComponent<ParticleSystem>().Stop();
            }
        }
        
    }

}