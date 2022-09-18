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
    [HideInInspector] public BasicStatos statosCharacter;
    CharacterFisic characterFisic;
    AnimationCharacter animCharacter;
    Wellpons wellpons;
    GameObject veiculoProximo;
    [SerializeField] Transform[] Coldrins;
    

    //Inputs 
    public InputsVar inputs;

    
    void Awake(){
        
        rb = transform.GetComponent<Rigidbody>();
        capsule = GetComponentInChildren<CapsuleCollider>();
        statosCharacter = new BasicStatos(this.gameObject,hp,shild,sp,new Inventario());
        characterFisic = new CharacterFisic(rb,capsule,statosCharacter,100,bonesAim);
                
    }

    void Start(){

        hud = FindObjectOfType<Hud>();
        animCharacter = new AnimationCharacter(statosCharacter,GetComponentInChildren<Animator>(),bonesAim,iKConstraint);
                
    }
    

    void Update(){

        if(statosCharacter.inControler && !hud.cursorVisible && !statosCharacter.pilotandoVeiculo){
            inputs.xInput = Input.GetAxisRaw("Horizontal");
            inputs.zInput = Input.GetAxisRaw("Vertical");
            inputs.xMause = Input.GetAxis("Mouse X");
            inputs.yMause = Input.GetAxis("Mouse Y");
            inputs.jumpInput =  Input.GetKey(KeyCode.Space);
            inputs.reload = Input.GetKey(KeyCode.R);            
            inputs.correrInput =  Input.GetKey(KeyCode.LeftShift);     
            inputs.foco = Input.GetMouseButton(1);
            inputs.fire = Input.GetMouseButton(0);

            if(Input.GetKeyDown(KeyCode.E))
                inputs.interagirInput = true;
            else if(Input.GetKeyUp(KeyCode.E))
                inputs.interagirInput = false;

            if(Input.GetKeyDown(KeyCode.LeftControl)) inputs.agaicharInput = !inputs.agaicharInput;
            
            if(Input.GetKeyDown(KeyCode.X)) inputs.armado = !inputs.armado;

            if(inputs.correrInput) inputs.agaicharInput = false;
            if(inputs.agaicharInput && inputs.jumpInput){
                inputs.agaicharInput = false;
                inputs.jumpInput = false;
            }

        }else{

            inputs.xInput = 0;
            inputs.zInput = 0;
            inputs.jumpInput =  false;            
            inputs.correrInput =  false;     
            inputs.foco = false;
            inputs.agaicharInput = false;
            inputs.interagirInput = false;         
            
        }

        RaycastHit hit;
        Ray ray = new Ray(hud.playerCam.gameObject.transform.position,hud.playerCam.gameObject.transform.forward);

        bool see = Physics.Raycast(ray.origin, ray.direction,out hit, 12,1 << 6,QueryTriggerInteraction.Collide);
        
        Debug.DrawRay(ray.origin, ray.direction,Color.red);
        
        if(see){
            statosCharacter.inventario.GetDrop(inputs.interagirInput, hit.collider.gameObject,transform,Coldrins);   
        }

        //wellpons.BulletReturn(transform.position);
        animCharacter.BonesControler(statosCharacter,inputs.fire,inputs.foco,characterFisic.CheckWall(checkWall.position,checkWallSize));
        characterFisic.Fire(inputs.fire,1,150,characterFisic.CheckWall(checkWall.position,checkWallSize));
        characterFisic.EntrarVeiculo(inputs.interagirInput,veiculoProximo);
        characterFisic.MoveSetVars(inputs.xInput,inputs.zInput,statosCharacter.speed,inputs.agaicharInput,inputs.agaicharInput,inputs.correrInput);


    }

    void FixedUpdate(){       

        characterFisic.Movimentation();   
        characterFisic.jump(inputs.jumpInput,jumpforce,GrondCheckPos,GrondCheckSize,animCharacter);

    }

    private void LateUpdate() {

        animCharacter.Mover(inputs.xInput,inputs.zInput);        
        animCharacter.Reload(inputs.reload);        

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

public struct InputsVar{
   public float xInput;
   public float zInput;
   public float xMause;
   public float yMause;
   public bool interagirInput;
   public bool jumpInput;
   public bool agaicharInput;
   public bool armado;
   public bool correrInput;
   public bool foco;
   public bool fire;
   public bool reload;
}
