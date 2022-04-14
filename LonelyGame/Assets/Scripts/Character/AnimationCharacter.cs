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
    BasicStatos statos;

    public AnimationCharacter(BasicStatos statos,Animator anim, MultiAimConstraint[] bonesAim, TwoBoneIKConstraint[] iK){

        this.anim = anim;
        this.bonesAim = bonesAim;
        this.iK = iK;
        this.statos = statos;

    }

    public void Mover(float x,float z){

        
        anim.SetFloat("Horizontal",Mathf.MoveTowards(anim.GetFloat("Horizontal"),x,4*Time.deltaTime));
        anim.SetFloat("Vertical",Mathf.MoveTowards(anim.GetFloat("Vertical"),z,4*Time.deltaTime));
        anim.SetFloat("speed",Mathf.MoveTowards(anim.GetFloat("speed"),statos.speed, 30 * Time.deltaTime));
    }

    public void BonesControler(BasicStatos statos,bool fire,bool foco, bool checkWall){
        
        if(statos.inControler){
            if(statos.pilotandoVeiculo){

                Piloting(statos.pilotandoVeiculo);               

            }else{

                Piloting(statos.pilotandoVeiculo);              
                
                if((fire || foco) && !checkWall){                             
                   
                }
                else{                   
                    
                }           

            }
        }else{
            
            Piloting(statos.pilotandoVeiculo);
               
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
