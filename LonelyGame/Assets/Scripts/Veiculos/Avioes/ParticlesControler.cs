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

    public void AtivaParticulas(float hp,float velocidade, bool inWater)
    {
        AtivaMotorQuebrado(hp , inWater);
        AsasTril(velocidade, inWater);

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
    
    void AsasTril(float velocidade, bool inWater)
    {   
        if(!inWater){
            if (velocidade > 100)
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
