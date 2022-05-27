using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wellpons
{
    /*
    private Transform wellponCanon;
    GameObject[] boxAmoon;
    //ParticleSystem fire;
    Tempo tempo = new Tempo();
    int bulletsInBox = 0;
    Transform cxBalas;

    public Wellpons(Transform wellponCanon,GameObject bullet, int bulletsInBox){
        
        this.wellponCanon = wellponCanon;
        this.bulletsInBox = bulletsInBox;
        cxBalas = wellponCanon.Find("BoxAmoon");

        boxAmoon = new GameObject[bulletsInBox];

        //fire = wellponCanon.Find("FireCanonFX").GetComponent<ParticleSystem>();

        for (int i = 0; i < boxAmoon.Length; i++)
        {
            GameObject bala = GameObject.Instantiate(bullet);
            bala.name = (i+1).ToString();
            bala.transform.SetParent(cxBalas);
            bala.GetComponent<Bullet>().gumOringem = cxBalas;
            bala.transform.localPosition = Vector3.zero;
            bala.transform.localRotation = Quaternion.Euler(0,0,0);
            boxAmoon[i] = bala;

        }
    }

    public void FireWellpon(bool atack, Inventario inventario,int Wellpon, int CadenciaTiroMS)
    {       

        if(statos.bullet1 > 0){

            //AnimationStart(atack);

            if(atack){                

                if(tempo.CronometroPorMileseg(CadenciaTiroMS)){
                    
                    FireBullet();

                    if(Wellpon == 1){
                        statos.bullet1 -= 1;
                    }
                    if(Wellpon == 2){
                        statos.bullet2 -= 1;
                    }

                }
            }
            
        }else{
            //AnimationStart(false);
        }

    }

    void FireBullet(){

        if(cxBalas.GetChild(0).gameObject != null){     
            GameObject bullet = cxBalas.GetChild(0).gameObject;

            if(!bullet.activeSelf){
                
                bullet.GetComponent<Rigidbody>().velocity = bullet.transform.forward * 300;
                bullet.GetComponent<TrailRenderer>().enabled = true; 
                bullet.SetActive(true);
                bullet.transform.SetParent(null);
                            
            }
        }          
    }

    public void BulletReturn(Vector3 posCharacter){
        
        for (int i = 0; i < boxAmoon.Length; i++){

            GameObject bullet = boxAmoon[i];

            if(bullet.activeSelf){

                if(Vector3.Distance(bullet.transform.position,posCharacter) > 200){

                    bullet.GetComponent<Bullet>().BulletOrigen();
                    i = boxAmoon.Length;

                }
            }
        }
        
    }
    */
    //void AnimationStart(bool active)
    //{
    //    if(active){
    //        if(!fire.isPlaying){
    //            fire.Play();
    //        }
    //    }else{
    //        if(fire.isPlaying){
    //            fire.Stop();
    //        }
    //    }
    //
    //}

}
