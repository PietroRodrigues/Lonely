using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class CharacterScript : MonoBehaviour
{
    [Header("Statos personagem")]
    [SerializeField] int hp;
    [SerializeField] int shild;
    [SerializeField] int sp;
    [SerializeField] int bullet1;
    [SerializeField] int bullet2;
    [SerializeField] int item;
    [SerializeField] float rotateSpeed;
    [SerializeField] Transform wellponsCanon;
    [SerializeField] GameObject bullet;
    [SerializeField] int bulletsMaxInBox;

    [Header("Propriedades de Salto")]
    [SerializeField] float jumpforce;  
    [SerializeField] float GrondCheckSize = 1f;
    [SerializeField] Transform GrondCheckPos;

    [Header("Checa Parede")]
    [SerializeField] Transform checkWall = null;
    [SerializeField] float checkWallSize = 1f;

    [Header("Propriedades para a Camera")]
    [SerializeField] public Transform TargetCamFoco;

    [SerializeField] private MultiAimConstraint[] bonesAim;
    [SerializeField] private  TwoBoneIKConstraint[] iKConstraint;

    [Header("Variaveis basicas")]
    Rigidbody rb;
    CapsuleCollider capsule;
    Hud hud;
    Inventario inventario;
    [HideInInspector] public BasicStatos statosCharacter;
    CharacterFisic characterFisic;
    AnimationCharacter animCharacter;
    Wellpons wellpons;
    GameObject veiculoProximo;
    [SerializeField] Transform[] Coldrins;
    

    //Inputs 
    float xInput;
    float zInput;
    float xMause;
    float yMause;
    bool interagirInput;
    bool jumpInput;
    bool agaicharInput;
    bool correrInput;
    bool foco;
    bool fire;
    bool reload;

    
    void Awake(){
        
        rb = transform.GetComponent<Rigidbody>();
        capsule = GetComponentInChildren<CapsuleCollider>();
        inventario = new Inventario();
        statosCharacter = new BasicStatos(this.gameObject,hp,shild,sp);
        characterFisic = new CharacterFisic(rb,capsule,statosCharacter,100,bonesAim);
                
    }

    void Start(){

        hud = FindObjectOfType<Hud>();
        animCharacter = new AnimationCharacter(statosCharacter,GetComponentInChildren<Animator>(),bonesAim,iKConstraint);
                
    }
    

    void Update(){

        if(statosCharacter.inControler && !hud.cursorVisible && !statosCharacter.pilotandoVeiculo){
            xInput = Input.GetAxisRaw("Horizontal");
            zInput = Input.GetAxisRaw("Vertical");
            xMause = Input.GetAxis("Mouse X");
            yMause = Input.GetAxis("Mouse Y");
            jumpInput =  Input.GetKey(KeyCode.Space);
            reload = Input.GetKey(KeyCode.R);            
            correrInput =  Input.GetKey(KeyCode.LeftShift);     
            foco = Input.GetMouseButton(1);
            fire = Input.GetMouseButton(0);

            if(Input.GetKeyDown(KeyCode.E))
                interagirInput = true;
            else if(Input.GetKeyUp(KeyCode.E))
                interagirInput = false;

            if(Input.GetKeyDown(KeyCode.LeftControl)) agaicharInput = !agaicharInput;
            if(correrInput) agaicharInput = false;
            if(agaicharInput && jumpInput){
                agaicharInput = false;
                jumpInput = false;
            }
        }else{

            xInput = 0;
            zInput = 0;
            jumpInput =  false;            
            correrInput =  false;     
            foco = false;
            agaicharInput = false;
            interagirInput = false;         
            
        }

        RaycastHit hit;
        Ray ray = new Ray(hud.playerCam.gameObject.transform.position,hud.playerCam.gameObject.transform.forward);

        bool see = Physics.Raycast(ray.origin, ray.direction,out hit, 10,1 << 6,QueryTriggerInteraction.Collide);
        
        if(see){
            inventario.GetDrop(interagirInput, hit.collider.gameObject,transform,Coldrins);
            Debug.DrawRay(ray.origin,ray.direction * hit.distance, Color.green);
            
        }else{
            Debug.DrawRay(ray.origin,ray.direction * 10, Color.red);
        }

        //wellpons.BulletReturn(transform.position);
        animCharacter.BonesControler(statosCharacter,fire,foco,characterFisic.CheckWall(checkWall.position,checkWallSize));
        characterFisic.Fire(fire,1,150,characterFisic.CheckWall(checkWall.position,checkWallSize));
        characterFisic.EntrarVeiculo(interagirInput,veiculoProximo);
        characterFisic.MoveSetVars(xInput,zInput,statosCharacter.speed,agaicharInput,agaicharInput,correrInput);


    }

    void FixedUpdate(){       

        characterFisic.Movimentation();   
        characterFisic.jump(jumpInput,jumpforce,GrondCheckPos,GrondCheckSize,animCharacter);

    }

    private void LateUpdate() {

        animCharacter.Mover(xInput,zInput);        
        animCharacter.Reload(reload);        

    }

    private void OnDrawGizmos() {

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(GrondCheckPos.position, GrondCheckSize);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(checkWall.position, checkWallSize);
        
    }
    
    private void OnTriggerStay(Collider other) {
      
        if(other.transform.root.GetComponent<StatosVeiculo>() != null){
            
            veiculoProximo = other.transform.root.gameObject;
            
        }
    }

    private void OnTriggerExit(Collider other) {        
        
        if(other.transform.root.GetComponent<StatosVeiculo>() != null){

            veiculoProximo = null;
        }

    }

}
