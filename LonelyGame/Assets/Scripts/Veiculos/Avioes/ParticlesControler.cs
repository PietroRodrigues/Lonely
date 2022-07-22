using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticlesControler
{
    ParticleSystem motorParticle;
    TrailRenderer[] asasFumaca;

    public ParticlesControler(Transform asasParticles,Transform motorParticles)
    {
        motorParticle = motorParticles.GetComponent<ParticleSystem>();
        asasFumaca = asasParticles.GetComponentsInChildren<TrailRenderer>();       
    }

    public void AtivaParticulas(float hp,float velocidade,float pitch, bool inWater)
    {
        AtivaMotorQuebrado(hp , inWater);
        AsasTril(velocidade,pitch, inWater);

    }

    void AtivaMotorQuebrado(float hp , bool inWater) {
        
        if(!inWater){
        if(hp <= 30)
        {
            if (motorParticle.isStopped || motorParticle.isPaused)
                motorParticle.Play();
        }
        else
        {           
            if (motorParticle.isPlaying)
                motorParticle.Stop();
        }
        }else{            
            if (motorParticle.isPlaying)
                motorParticle.Stop();
        }
        
    }
    
    void AsasTril(float velocidade,float pitch, bool inWater)
    {   
        if(!inWater){
            if (velocidade > 170 && pitch == -1)
            {
                for (int i = 0; i < asasFumaca.Length; i++)
                {
                    if (!asasFumaca[i].emitting)
                        asasFumaca[i].emitting = true;
                }

            }
            else
            {
                for (int i = 0; i < asasFumaca.Length; i++)
                {
                    if (asasFumaca[i].emitting)
                        asasFumaca[i].emitting = false;
                }
            }
        }else{
            for (int i = 0; i < asasFumaca.Length; i++)
            {
                if (asasFumaca[i].emitting)
                    asasFumaca[i].emitting = false;
            }
        }

        

    }
}
