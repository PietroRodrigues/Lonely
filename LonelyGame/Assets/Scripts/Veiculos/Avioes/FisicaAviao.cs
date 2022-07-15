using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FisicaAviao
{   
    FisicaUniversal fisicaUniversalPlano;      
    private Rigidbody rb;

    float F = 0;  
    public float a = 0;
    float aMax = 200;  
    Vector3 centerOfMass2;


    //variaveis para Sustentação (L = Cl * p/2 * s * (v * v))
    float L; //Força de Sustentação
    float Cl = 1.4f; //Coeficiente de Sustentação
    float p = 1.225f;
    float s = 18.70f; // Area da asa
    float v; //Velocidade
    double Fg;
    Vector3 aerodinamica;

    private bool noChao = false;
    StatosVeiculo statos;
    Metraladora metralhadora;
    BuoyancyObject buoyancyObject;
    Hud hud;

    public bool NoChao { get => noChao; set => noChao = value; }

    public FisicaAviao(Rigidbody rb, StatosVeiculo statos, Metraladora metralhadora,FisicaUniversal fisicaUniversalPlano, BuoyancyObject buoyancyObject, Hud hud)
    {
        this.rb = rb;
        this.statos = statos;
        this.metralhadora = metralhadora;
        this.fisicaUniversalPlano = fisicaUniversalPlano;
        this.buoyancyObject = buoyancyObject;
        this.hud = hud;
        NoChao = true;

    }

    public void Control()
    {
        if(Camera.main != null){
            if(Camera.main.GetComponent<CamControler>() != null){
                if(Camera.main.GetComponent<CamControler>().characterSeted != null){
                    CharacterScript characterSeted = Camera.main.GetComponent<CamControler>().characterSeted;

                    bool VeiculoAtivado = characterSeted.statos.pilotandoVeiculo && characterSeted.statos.veiculo == rb.gameObject;

                    if (VeiculoAtivado)
                    {            
                        if (characterSeted.statos.pilotandoVeiculo && characterSeted.statos.veiculo == rb.gameObject){
                            
                            if(!buoyancyObject.underWater){
                            
                                if(JoystickMap.Btn()  == "A" || Input.GetKey(KeyCode.W)){       
                                    
                                    if(noChao){
                                        a = Mathf.MoveTowards(a, aMax, 15 * Time.deltaTime);
                                    }else{
                                        a = Mathf.MoveTowards(a, aMax, 10 * Time.deltaTime);
                                    }                    
                                }
                                                    

                                if (JoystickMap.Btn() == "X" || Input.GetKey(KeyCode.S))
                                {   
                                    if(hud != null){
                                        if(hud.altura < 6){                        
                                            a = Mathf.MoveTowards(a, 0, 10 * Time.deltaTime);     
                                        }else{
                                            a = Mathf.MoveTowards(a, 50, 10 * Time.deltaTime);
                                        }
                                    }
                                }

                            }else{
                                a = Mathf.MoveTowards(a, 0, 500 * Time.deltaTime);
                            }                                 

                            if (VeiculoAtivado && Input.GetMouseButton(0))
                            {
                                metralhadora.Ponto50(true, statos);
                            }
                            else
                            {
                                metralhadora.Ponto50(false, statos);
                            }

                            float r = Vector3.Distance(rb.transform.position, new Vector3(rb.transform.position.x,-500,rb.transform.position.z));
                            Fg = fisicaUniversalPlano.GravidadeUniversal(rb.mass,fisicaUniversalPlano.planetMass,r);
                            F = rb.mass * a;             
                            v = rb.velocity.sqrMagnitude * 3.6f;
                            L = Cl * p/2 * s * (v * v);
                            rb.drag = a / 50;

                            if(L > Fg)
                                L = (float)Fg;           

                            if(rb.drag < 2)
                                rb.drag = 2;
                            else if(rb.drag > 3)
                                rb.drag = 3;                                 

                        }                        
                    }
                }
            }
        }        
    }


    public void AplicaForca(){
        
        rb.AddForce(rb.transform.forward * F,ForceMode.Force);
        rb.AddForce((rb.transform.up * L).normalized,ForceMode.Force);       

    }   

}
