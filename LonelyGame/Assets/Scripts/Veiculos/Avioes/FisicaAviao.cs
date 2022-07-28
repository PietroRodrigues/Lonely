using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FisicaAviao
{
   FisicaUniversal fisicaUniversalPlano;
   private Rigidbody rb;

   float F = 0;
   public float aceleration = 0;
   float acelerationOld = 0;
   float aMax = 200;
   Vector3 centerOfMass2;
   public float potencia = 0;

   //variaveis para Sustentação (L = Cl * p/2 * s * (v * v))
   float L; //Força de Sustentação
   float Cl = 1.4f; //Coeficiente de Sustentação
   float p = 1.225f;
   float s = 18.70f; // Area da asa
   float v; //Velocidade
   double Fg;
   Vector3 aerodinamica;

   private bool noChao = false;
   StatosVeiculo statosVeiculo;
   Metraladora metralhadora;
   BuoyancyObject buoyancyObject;

   bool maisPotencia;
   bool menosPotencia;

   public bool NoChao { get => noChao; set => noChao = value; }

   public FisicaAviao(Rigidbody rb, StatosVeiculo statosVeiculo, Metraladora metralhadora, FisicaUniversal fisicaUniversalPlano, BuoyancyObject buoyancyObject)
   {
      this.rb = rb;
      this.statosVeiculo = statosVeiculo;
      this.metralhadora = metralhadora;
      this.fisicaUniversalPlano = fisicaUniversalPlano;
      this.buoyancyObject = buoyancyObject;
      NoChao = true;

   }

   public void Control()
   {
      if (Camera.main != null)
      {
         if (Camera.main.GetComponent<CamControler>() != null)
         {
            if (Camera.main.GetComponent<CamControler>().characterSeted != null)
            {
               CharacterScript characterSeted = Camera.main.GetComponent<CamControler>().characterSeted;

               bool VeiculoAtivado = characterSeted.statosCharacter.pilotandoVeiculo && characterSeted.statosCharacter.veiculo == rb.gameObject;

               if (VeiculoAtivado)
               {
                  if (characterSeted.statosCharacter.pilotandoVeiculo && characterSeted.statosCharacter.veiculo == rb.gameObject)
                  {
                     float r = Vector3.Distance(rb.transform.position, new Vector3(rb.transform.position.x, -500, rb.transform.position.z));
                     Fg = fisicaUniversalPlano.GravidadeUniversal(rb.mass, fisicaUniversalPlano.planetMass, r);
                     F = rb.mass * aceleration;
                     v = rb.velocity.sqrMagnitude * 3.6f;
                     L = Cl * p / 2 * s * (v * v);
                     rb.drag = aceleration / 50;

                     if (L > Fg)
                        L = (float)Fg;

                     if (rb.drag < 2)
                        rb.drag = 2;
                     else if (rb.drag > 3)
                        rb.drag = 3;

                  }
               }
            }
         }
      }
   }

   public void Profundor(bool maisPotencia, bool menosPotencia, Vector3 vetorDir)
   {
      this.maisPotencia = maisPotencia;
      this.menosPotencia = menosPotencia;

      Potencia(statosVeiculo.altura, vetorDir);

   }

   void Potencia(int altura, Vector3 vetorDir)
   {
      float aAlvo = 0;
      bool neutro = (!maisPotencia && !menosPotencia);
      Vector3 aviaoPos = new Vector3(0, rb.transform.position.y, 0);
      Vector3 narizPos = new Vector3(0, vetorDir.y, 0);
      float dirNariz = Vector3.Distance(aviaoPos, narizPos);

      if (!buoyancyObject.underWater)
      {
         dirNariz = (altura < 6) ? 0 : (narizPos.y > aviaoPos.y) ? Mathf.Abs(dirNariz) * -1 : Mathf.Abs(dirNariz);

         if (maisPotencia)
         {
            potencia = Mathf.MoveTowards(potencia, 10, Time.deltaTime);
            aAlvo = aMax;
         }

         if (menosPotencia)
         {
            potencia = Mathf.MoveTowards(potencia, 10, Time.deltaTime);
            aAlvo = aMax / 2;
         }

         if (neutro)
         {
            potencia = Mathf.MoveTowards(potencia, 10, Time.deltaTime);
         }

         potencia = (potencia < 5) ? 5 : potencia;
         potencia = (potencia > 10) ? 10 : potencia;


         if (altura < 6 && menosPotencia)
            aAlvo = 0;


         if (!neutro)
         {
            aceleration = Mathf.MoveTowards(aceleration, aAlvo + dirNariz, potencia * Time.deltaTime);
            acelerationOld = aceleration - dirNariz;
         }
         else
         {
            aceleration = Mathf.MoveTowards(aceleration, acelerationOld + dirNariz, potencia * Time.deltaTime);
         }

      }else{
         aceleration = 0;
         aAlvo = 0;
         potencia = 0;
      }

      if (aceleration > aMax + dirNariz)
         aceleration = aMax + dirNariz;

      if (aceleration < 0)
         aceleration = 0;

   }

   public void AplicaForca()
   {

      rb.AddForce(rb.transform.forward * F, ForceMode.Force);
      rb.AddForce((rb.transform.up * L).normalized, ForceMode.Force);

   }

}
