using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamControler : MonoBehaviour
{
    public int indc = 0;
    [SerializeField] private GameObject[]
    characterInWord;
    [HideInInspector] public CharacterScript characterSeted;
    [Range(1,100)][SerializeField]
    float SpeedCamSwith = 5;
    [SerializeField]
    float mouseSensivity = 8;
    
    // Character
    [SerializeField] 
    float camDistance = 4;
    [SerializeField] 
    float camAltura = 0;
    [SerializeField] 
    float camPan = -0.35f;
    [SerializeField] 
    Vector2 pithMinMax = new Vector2(-40, 85);

    // Veiculo
    [SerializeField] 
    float camDistanceInVeiculo = 30;
    [SerializeField] 
    float camAlturaInVeiculo = 2;
    [SerializeField] 
    float camPanInVeiculo = 0;

    //variaveis reutilizaveis;
    Hud hud;
    float camDistanceCx;
    float camAlturaCx;
    float camPanCx;
    Vector3 rotationSmoothSpeed;
    float rotationSmoothTime = 0.12f;
    RaycastHit hit;
    Vector3 rotationAtual;
    Vector3 tgCam;

    float yaw;
    float pitch;

    void Awake(){
        camPanCx = camPan;
        camAlturaCx = camAltura;
        camDistanceCx = camDistance;
    }

    void Start(){

        hud = FindObjectOfType<Hud>();
        SelectCharacter();

    }
    
    void Update() {
        
        CamFoco(Input.GetMouseButton(1));

        InvertSide(Input.GetKeyDown(KeyCode.X));

        SwitchCharacter(Input.GetKeyDown(KeyCode.Tab)); 

    }

    void LateUpdate()
    {
        CamAplicaPosRot();
    }

    Vector3 CamRotationOrbital(float eixoX, float eixoY){

        if(!hud.cursorVisible){
            
            yaw += eixoX * mouseSensivity;
            pitch -= eixoY * mouseSensivity;
            pitch = Mathf.Clamp(pitch , pithMinMax.x ,pithMinMax.y);
         
            rotationAtual = Vector3.SmoothDamp(rotationAtual, new Vector3(pitch,yaw),ref rotationSmoothSpeed,rotationSmoothTime);

        }

        return rotationAtual;
    }

    float CamDistance(bool estadoCharacter){

        if(!estadoCharacter)
            camDistance = Mathf.MoveTowards(camDistance,camDistanceCx,SpeedCamSwith * Time.deltaTime);
        else
            camDistance = Mathf.MoveTowards(camDistance,camDistanceInVeiculo,SpeedCamSwith * Time.deltaTime);

        return camDistance;
       
    }

    float CamAltura(bool estadoCharacter){

        if(!estadoCharacter)
            camAltura = Mathf.MoveTowards(camAltura,camAlturaCx,SpeedCamSwith * Time.deltaTime);
        else
            camAltura = Mathf.MoveTowards(camAltura,camAlturaInVeiculo,SpeedCamSwith * Time.deltaTime);

        return camAltura;

    }

    float CamPan(bool estadoCharacter){

        if(characterSeted.statosCharacter.armado){

            if(!estadoCharacter)
                camPan = Mathf.MoveTowards(camPan,camPanCx,(SpeedCamSwith/4) * Time.deltaTime);
            else
                camPan = Mathf.MoveTowards(camPan,camPanInVeiculo,(SpeedCamSwith/4) * Time.deltaTime);

        }else{
            camPan = Mathf.MoveTowards(camPan,0,(SpeedCamSwith/4) * Time.deltaTime);
        }

        return camPan;
    }

    Vector3 CamPos(){

        if(characterSeted == null){
            return Vector3.zero;
        }            

        bool characterPilotando = characterSeted.statosCharacter.pilotandoVeiculo;

        if(!characterPilotando){
            tgCam = characterSeted.TargetCamFoco.position;
        }else{
            tgCam = characterSeted.statosCharacter.veiculo.GetComponent<ObjCameraSetings>().TgCam.position;
        }

        Vector3 distance =  transform.forward * CamDistance(characterPilotando);

        Vector3 altura =  transform.up * CamAltura(characterPilotando);

        Vector3 pam =  transform.right * CamPan(characterPilotando);

        Vector3 camPos = (tgCam + altura) - (distance + pam);

        return camPos;

    }

    Vector3 CamColider(){
        
        Vector3 pos = Vector3.zero;
        Vector3 camPos = CamPos();
        
        bool see = Physics.Linecast(tgCam,camPos, out hit,1,QueryTriggerInteraction.Ignore);

        if(see){
            pos = hit.point + (tgCam - camPos) * 0.1f;
        }else{
            pos = camPos;
        }
        
        return pos;

    }

    void CamAplicaPosRot(){
        
        transform.localEulerAngles = CamRotationOrbital(Input.GetAxis("Mouse X"),Input.GetAxis("Mouse Y"));
        
        transform.position = CamColider();        
        
    }

    void SelectCharacter(){

        for (int i = 0; i < characterInWord.Length; i++)
        {
            if(characterInWord[i].gameObject.activeSelf){
                if(characterInWord[i].GetComponent<CharacterScript>() != null){
                    if(characterInWord[i] != null || characterInWord[i].activeSelf){

                        if(indc == i){
                            characterSeted = characterInWord[i].GetComponent<CharacterScript>();
                            characterSeted.statosCharacter.inControler = true;

                            foreach (GameObject character in characterInWord)
                            {   
                                if(character != characterSeted.gameObject)
                                    character.GetComponent<CharacterScript>().statosCharacter.inControler = false;                        
                            }

                        }

                    }
                }
            }

        }

    }

    public void SwitchCharacter(bool inputDown){

        if(inputDown){
            
            indc++;
            
            if(indc > 2)
               indc = 0;

            SelectCharacter();
        }

    }

    public void CamFoco(bool inputPress){

        if(inputPress){
            GetComponent<Camera>().fieldOfView = Mathf.Lerp(GetComponent<Camera>().fieldOfView, 20f, 0.1f);
        }else{
            GetComponent<Camera>().fieldOfView = Mathf.Lerp(GetComponent<Camera>().fieldOfView, 50f, 0.1f);
        }
    }

    public void InvertSide(bool inputDown){
        
        if(inputDown){
            if(camPan > 0)
                camPanCx = -camPanCx;
            else if(camPan < 0)
                camPanCx = Mathf.Abs(camPanCx);
        }
    }

}
