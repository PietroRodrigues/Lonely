using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticlesControler
{
    ParticleSystem motorPretaFumaca;
    ParticleSystem motorFumacaEscap;
    ParticleSystem motorFumacaPretaEscap;
    TrailRenderer[] asasFumaca;

    public ParticlesControler(Transform asasParticles,Transform motorParticles)
    {
        motorPretaFumaca = motorParticles.Find("FumacaPretaMotor").GetComponent<ParticleSystem>();
        motorFumacaEscap = motorParticles.Find("FumacaEscap").GetComponent<ParticleSystem>();
        motorFumacaPretaEscap = motorParticles.Find("FumacaPretaEscap").GetComponent<ParticleSystem>();

        asasFumaca = asasParticles.GetComponentsInChildren<TrailRenderer>();       
    }


     public void AtivaParticulas(float hp,float velocidade)
    {
        AtivaMotorQuebrado(hp);
        AtivarEscap(hp, velocidade);
        AsasTril(velocidade);

    }

    void AtivaMotorQuebrado(float hp) { 

        if(hp <= 10)
        {
            if (motorPretaFumaca.isStopped || motorPretaFumaca.isPaused)
                motorPretaFumaca.Play();
        }
        else
        {
            if (motorPretaFumaca.isPlaying)
                motorPretaFumaca.Stop();
        }

        if(hp <= 30)
        {
            if (motorFumacaPretaEscap.isStopped || motorFumacaPretaEscap.isPaused)
                motorFumacaPretaEscap.Play();

        }
        else
        {
           
            if (motorFumacaPretaEscap.isPlaying)
                motorFumacaPretaEscap.Stop();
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

    void AtivarEscap(float hp, float velocidade)
    {
        if (velocidade > 100)
        {
            if (hp > 30)
            {
                if (motorFumacaEscap.isStopped || motorFumacaEscap.isPaused)
                    motorFumacaEscap.Play();
              
            }
            else
            {
                if (motorFumacaEscap.isPlaying)
                    motorFumacaEscap.Pause();
              
            }
        }
        else
        {
            if (motorFumacaEscap.isPlaying)
                motorFumacaEscap.Stop();          
        }
        
    }
}
