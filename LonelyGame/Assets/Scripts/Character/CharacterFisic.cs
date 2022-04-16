using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class CharacterFisic
{
    BasicStatos statos;
    Rigidbody rb;
    Transform character;
    CapsuleCollider capsule;
    Wellpons wellpons;
    float jumpForce;
    MultiAimConstraint[] bonesAim;
    Vector3 moveAmount;
    Vector3 smootMoveSpeed;

    float xInput = 0;
    float zInput = 0;   


    public CharacterFisic(Rigidbody rb,CapsuleCollider capsule, BasicStatos statos,float jumpForce,Wellpons wellpons,MultiAimConstraint[] bonesAim){

        this.rb = rb;
        this.capsule = capsule;
        this.statos = statos;
        this.wellpons = wellpons;
        this.jumpForce = jumpForce;
        this.bonesAim = bonesAim;

    }

    public void MoveSetVars(float xInput, float zInput,float speed,bool foco,bool agaichado, bool correndoFast){       

        if(statos.inControler){

            moveAmount = Vector3.zero;
            this.xInput = xInput;
            this.zInput = zInput;
            float speedSet = 0;

            if(this.xInput == 0 &&  this.zInput == 0){
                speedSet = 0;
            }else{
                if(!agaichado && !correndoFast){
                    speedSet = 6.666666f;
                }else if(agaichado && !correndoFast){
                    speedSet = 3.333333f;
                }else if((correndoFast && !agaichado && !foco)){
                    speedSet = 10;
                }
            }            

            statos.speed = Mathf.MoveTowards(statos.speed, speedSet, Time.deltaTime * 30);

            if(statos.armado){

                if(this.zInput == 1){
                    moveAmount = Vector3.SmoothDamp(moveAmount, rb.transform.forward, ref smootMoveSpeed, 0.15f);
                
                }else if(this.zInput == -1){
                    moveAmount = Vector3.SmoothDamp(moveAmount, -rb.transform.forward, ref smootMoveSpeed, 0.15f);                    
                }        
                if(this.xInput == 1){
                    moveAmount = Vector3.SmoothDamp(moveAmount, rb.transform.right , ref smootMoveSpeed, 0.15f);
                
                }else if(this.xInput == -1){
                    moveAmount = Vector3.SmoothDamp(moveAmount, -rb.transform.right, ref smootMoveSpeed, 0.15f);                
                }

            }else{

                //if(this.xInput != 0 || this.zInput != 0){
                    moveAmount = Vector3.SmoothDamp(moveAmount, rb.transform.forward, ref smootMoveSpeed, 0.15f);
                //}               

            }                
                       
        }

    }

    public void Movimentation(){
        //Set Direction Focos
        if(statos.inControler){
            if(!statos.pilotandoVeiculo){               

                rb.MovePosition((rb.position + moveAmount.normalized * (statos.speed) * Time.fixedDeltaTime));

                float camY = Camera.main.transform.localRotation.eulerAngles.y;
                
                if(statos.armado){

                    rb.transform.localRotation = Quaternion.Slerp(rb.transform.localRotation, Quaternion.Euler(0, camY + rb.transform.localRotation.y, 0), Time.deltaTime * 15);

                }else{
                
                    if(this.xInput == 1){                        
                        rb.transform.localRotation = Quaternion.Slerp(rb.transform.localRotation, Quaternion.Euler(0,camY + 90f,0), Time.deltaTime * 15);
                    }
                    if(this.xInput == -1){
                        rb.transform.localRotation = Quaternion.Slerp(rb.transform.localRotation, Quaternion.Euler(0,camY - 90f,0), Time.deltaTime * 15);                     
                    }        
                    if(this.zInput == 1){
                        rb.transform.localRotation = Quaternion.Slerp(rb.transform.localRotation, Quaternion.Euler(0,camY,0), Time.deltaTime * 15);

                    }
                    if(this.zInput == -1){
                        rb.transform.localRotation = Quaternion.Slerp(rb.transform.localRotation, Quaternion.Euler(0,camY - 180f,0), Time.deltaTime * 15);                                
                    }
                }                
            }
        }
    }


    public void jump(bool junpInput,float jumpForce,Transform GrondCheckPos,float GrondCheckSize,AnimationCharacter animCharacter){

        Collider[] hitColiders = Physics.OverlapSphere(GrondCheckPos.position,GrondCheckSize);

        int hits = 0;

        for (int i = 0; i < hitColiders.Length; i++)
        {
            if(!hitColiders[i].isTrigger)
                hits++;
        }

        if(hits > 1){
            statos.isGrounded = true;              
        }else{
            statos.isGrounded = false;                            
        }          

        animCharacter.Jump(!statos.isGrounded);

        if(junpInput && statos.isGrounded){
            
            rb.AddForce(rb.transform.up * jumpForce, ForceMode.Impulse);         
        }
      
    }

    public void Fire(bool fire,int armaSeted,int cadencia,bool CheckWall){
        
        if(fire && !CheckWall){
            wellpons.FireWellpon(true,statos,armaSeted,cadencia);
        }else{
            wellpons.FireWellpon(false,statos,armaSeted,cadencia);
        }

    }

    public bool CheckWall(Vector3 checkWall,float checkWallSize){

       Collider[] hitColiders = Physics.OverlapSphere(checkWall,checkWallSize);

        int hits = 0;

        for (int i = 0; i < hitColiders.Length; i++)
        {
            if(!hitColiders[i].isTrigger)
                hits++;
        }

        if(hits < 2){
            return false;              
        }else{
            return true;                            
        }

    }

    public void EntrarVeiculo(bool interagirInput, GameObject veiculoProximo){      

        if (statos.inControler)
        {
            if(interagirInput){
                if(veiculoProximo != null){           
                    foreach (Transform acento in veiculoProximo.GetComponent<AviaoControl>().acentos)
                    {
                        if (acento.childCount == 0)
                        {                      
                            statos.pilotandoVeiculo = true;
                            statos.veiculo = veiculoProximo.gameObject;
                            statos.veiculo.layer = LayerMask.NameToLayer("Ignore Raycast");                
                            DesativaTudo(acento);            
                            
                        }
                    }
                }
            }
        }
        
    }

    void DesativaTudo(Transform banco){
      
        statos.character.GetComponent<SphereCollider>().enabled = false;
        statos.character.GetComponent<Rigidbody>().isKinematic = true;
        statos.character.GetComponentInChildren<CapsuleCollider>().enabled = false;
        statos.character.transform.SetParent(banco);
        statos.character.transform.localPosition = Vector3.zero;
        statos.character.transform.localRotation = Quaternion.Euler(Vector3.zero);
        
    }

}
