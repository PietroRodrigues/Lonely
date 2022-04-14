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


     public void AtivaParticulas(float hp,float velocidade)
    {
        AtivaMotorQuebrado(hp);
        AsasTril(velocidade);

    }

    void AtivaMotorQuebrado(float hp) {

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
        
    }
    
    void AsasTril(float velocidade)
    {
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
    }
}
