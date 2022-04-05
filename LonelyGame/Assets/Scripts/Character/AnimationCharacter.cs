using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class AnimationCharacter
{
    Animator anim;
    float xf;
    float yf;
    MultiAimConstraint[] bonesAim;
    TwoBoneIKConstraint[] iK;

    public AnimationCharacter(Animator anim, MultiAimConstraint[] bonesAim, TwoBoneIKConstraint[] iK){

        this.anim = anim;
        this.bonesAim = bonesAim;
        this.iK = iK;

    }

    public void Mover(float x,float z){      

        anim.SetFloat("Horizontal",Mathf.MoveTowards(anim.GetFloat("Horizontal"),x,4*Time.deltaTime));
        anim.SetFloat("Vertical",Mathf.MoveTowards(anim.GetFloat("Vertical"),z,4*Time.deltaTime));     
    }

    public void BonesControler(BasicStatos statos,bool fire,bool foco, bool checkWall){
        
        if(statos.inControler){
            if(statos.pilotandoVeiculo){

                Piloting(statos.pilotandoVeiculo);
                for (int i = 0; i < iK.Length; i++)
                {
                    iK[i].weight = Mathf.MoveTowards(iK[i].weight,0,5 * Time.deltaTime);    
                }
                for (int i = 0; i < bonesAim.Length; i++)
                {
                    bonesAim[i].weight = Mathf.MoveTowards(bonesAim[i].weight,0,5 * Time.deltaTime);    
                }
                anim.SetLayerWeight(1,Mathf.MoveTowards(anim.GetLayerWeight(1),0,5 * Time.deltaTime));
                anim.SetLayerWeight(2,Mathf.MoveTowards(anim.GetLayerWeight(2),0,5 * Time.deltaTime));

            }else{

                Piloting(statos.pilotandoVeiculo);
                for (int i = 0; i < iK.Length; i++)
                {
                    iK[i].weight = Mathf.MoveTowards(iK[i].weight,1,5 * Time.deltaTime);    
                }
                
                bonesAim[0].weight = Mathf.MoveTowards(bonesAim[0].weight,1,5 * Time.deltaTime);
                bonesAim[2].weight = Mathf.MoveTowards(bonesAim[2].weight,0.5f,5 * Time.deltaTime);
                bonesAim[3].weight = Mathf.MoveTowards(bonesAim[3].weight,1,5 * Time.deltaTime);
                
                if((fire || foco) && !checkWall){
                    bonesAim[1].weight = Mathf.MoveTowards(bonesAim[1].weight,1,5 * Time.deltaTime);                    
                    anim.SetLayerWeight(1,Mathf.MoveTowards(anim.GetLayerWeight(1),1,5 * Time.deltaTime));
                }
                else{
                    bonesAim[1].weight = Mathf.MoveTowards(bonesAim[1].weight,0,5 * Time.deltaTime);
                    anim.SetLayerWeight(1,Mathf.MoveTowards(anim.GetLayerWeight(1),0,5 * Time.deltaTime));
                }
                
                anim.SetLayerWeight(2,Mathf.MoveTowards(anim.GetLayerWeight(2),1,5 * Time.deltaTime));

            }
        }else{
                Piloting(statos.pilotandoVeiculo);
                for (int i = 0; i < iK.Length; i++)
                {
                    iK[i].weight = Mathf.MoveTowards(iK[i].weight,0,5 * Time.deltaTime);    
                }
                for (int i = 0; i < bonesAim.Length; i++)
                {
                    bonesAim[i].weight = Mathf.MoveTowards(bonesAim[i].weight,0,5 * Time.deltaTime);    
                }
                anim.SetLayerWeight(1,Mathf.MoveTowards(anim.GetLayerWeight(1),0,5 * Time.deltaTime));
                for (int i = 0; i < iK.Length; i++)
                {
                    iK[i].weight = Mathf.MoveTowards(iK[i].weight,0,5 * Time.deltaTime);    
                }
                for (int i = 0; i < bonesAim.Length; i++)
                {
                    bonesAim[i].weight = Mathf.MoveTowards(bonesAim[i].weight,0,5 * Time.deltaTime);    
                }
                anim.SetLayerWeight(1,Mathf.MoveTowards(anim.GetLayerWeight(1),0,5 * Time.deltaTime));
        }

    }

    
    public void Jump(bool InAr){
        
        anim.SetBool("inGraund",InAr);

    }

    public void FireShot(bool fireShot){
        
        anim.SetBool("fire",fireShot);
        
    }

    public void Reload(bool reload){
        
        anim.SetBool("Reload",reload);
        
    }

    public void Piloting(bool pilot){
        
        anim.SetBool("Piloting", pilot);

    } 

}
