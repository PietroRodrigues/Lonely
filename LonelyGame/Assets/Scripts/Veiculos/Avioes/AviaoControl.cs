using UnityEngine;

[RequireComponent(typeof(Rigidbody))]

public class AviaoControl : MonoBehaviour
{
    [SerializeField] Transform vetorDir;
    FisicaUniversal fisicaUniversalPlano;
    [SerializeField] float freio = 10;
    private Motor motor = null;
    private Metraladora metralhadora = null;
    private FlapsScript Flaps = null;
    private FisicaAviao fisicaAviao = null;
    private ParticlesControler particlesControl = null;
    [HideInInspector]public BuoyancyObject buoyancyObject = null;
    Hud hud;
    CharacterScript characterSeted;

    [HideInInspector]
    public StatosVeiculo statos = null;

    [SerializeField] private int Life;
    [SerializeField] private int Shild;
    [SerializeField] private int bulletMunition;
    [SerializeField] private int bombsMunition;

    [Header("Componentes de Armas")]
    [SerializeField] private Transform[] metralhadoras = null;
    [SerializeField] private GameObject bullet = null;
    [SerializeField] private int bulletsInBox = 0;

    [Header("Componentes do Motor")]
    [SerializeField] private GameObject elice = null;

    [Header("Componentes de Controle")]
    [SerializeField] private Transform[] flapsTraz = null;
    [SerializeField] private Transform[] flapsfront = null;
    [SerializeField] private Transform flapRabeta = null;

    [Header("Particulas")]
    [SerializeField] private Transform motorParticles = null;
    [SerializeField] private Transform asaParticles = null;
    
    [Header("Rodas")]
    [SerializeField] private WheelCollider[] rodas = null;

    [Header("Componentes de Interação")]
    [SerializeField] public Transform[] acentos = null;
    [SerializeField] public Transform saida = null;

    [Header("Direção do aviao")]

    [Header("Physics")]       
    [Tooltip("Arfagem, guinada, Rolagem")] public Vector3 turnTorque = new Vector3(5f, 5f, 30f);
    Vector3 turnTorqueInitial;
    [Tooltip("Multiplicador para todas as forças")] public float forceMult = 100f;

    [Header("Autopilot")]
    [Tooltip("Sensibilidade para voo com piloto automático.")] public float sensitivity = 5f;
    [Tooltip("Ângulo em que o avião entra totalmente no alvo.")] public float aggressiveTurnAngle = 10f;

    [Header("Input")]
    [SerializeField] [Range(-1f, 0.5f)] private float pitch = 0f;
    [SerializeField] [Range(-1f, 1f)] private float yaw = 0f;
    [SerializeField] [Range(-1f, 1f)] private float roll = 0f;

    [Range(-1f, 1f)] private float pitchFlaps = 0f;
    [Range(-1f, 1f)] private float rollFlaps = 0f;

    Camera cam;

    public float Pitch { set { pitch = Mathf.Clamp(value, -1f, 0.5f); } get { return pitch; } }
    public float Yaw { set { yaw = Mathf.Clamp(value, -1f, 1f); } get { return yaw; } }
    public float Roll { set { roll = Mathf.Clamp(value, -1f, 1f); } get { return roll; } }

    private Rigidbody rigid;
   
    private bool camLoked;
    private bool horizontalOverride = false;
    private bool verticalOverride = false;
    private float deleySaida;
        
    private void Awake() {
        
        turnTorqueInitial = turnTorque;
        rigid = GetComponent<Rigidbody>();
                
    }

    private void Start() {

        hud = FindObjectOfType<Hud>();
        fisicaUniversalPlano = FindObjectOfType<FisicaUniversal>();
        statos = new StatosVeiculo(Life,Shild,bulletMunition,bombsMunition);
        metralhadora = new Metraladora(metralhadoras, bullet, bulletsInBox);
        Flaps = new FlapsScript(flapsTraz, flapsfront, flapRabeta);
        buoyancyObject = GetComponent<BuoyancyObject>();          
        fisicaAviao = new FisicaAviao(rigid, statos, metralhadora, fisicaUniversalPlano,buoyancyObject,hud);
        motor = new Motor(elice, fisicaAviao);          
        particlesControl = new ParticlesControler(asaParticles, motorParticles);
        Collisores colisoresAviao = gameObject.AddComponent<Collisores>() as Collisores;
        colisoresAviao.fisica = fisicaAviao;
        
    }

    private void Update() {

        if(hud == null){
            Debug.LogWarning("nenhum HUD encontradono no veiculo " + this.gameObject.name);
        return;
        }

        characterSeted = hud.playerCam.GetComponent<CamControler>().characterSeted;

        if (characterSeted.statos.pilotandoVeiculo && characterSeted.statos.veiculo == this.gameObject)
        {   
            statos.inService = true;

            horizontalOverride = false;
            verticalOverride = false;
            
            float inputVertical = JoystickMap.Vertical();
            float inputHorizontal = JoystickMap.Horizontal();
            bool maisPotencia = JoystickMap.Btn()  == "A" || Input.GetKey(KeyCode.LeftShift);
            bool menosPotencia = JoystickMap.Btn()  == "X" || Input.GetKey(KeyCode.LeftControl);
            
            fisicaAviao.Profundor(maisPotencia,menosPotencia, vetorDir.position);
            metralhadora.Ponto50(Input.GetMouseButton(0), statos,!buoyancyObject.underWater);

            if (Mathf.Abs(inputHorizontal) > .25f)
            {
                horizontalOverride = true;
                
            }

            if (Mathf.Abs(inputVertical) > .25f)
            {
                verticalOverride = true;
    
            }

            if(Input.GetKey(KeyCode.C)){
                verticalOverride = true; 
                horizontalOverride= true;              
            }

            float autoYaw = 0f;
            float autoPitch = 0f;
            float autoRoll = 0f;

            if (hud.MouseAimPos != null)
                RunAutopilot(hud.MouseAimPos, out autoYaw, out autoPitch, out autoRoll);
            
            yaw = (verticalOverride) ? 0 : autoYaw;
            pitch = (verticalOverride) ? ((inputVertical >= 0.5f)? 0.5f : inputVertical) : autoPitch;
            roll = (horizontalOverride) ? inputHorizontal : autoRoll;

            pitchFlaps = pitch;
            rollFlaps = roll;

            if(fisicaAviao.aceleration == 0){
                yaw = 0;
                pitch = 0;
                roll = 0;
            }
            

            if (JoystickMap.Btn() == "Y" || Input.GetKey(KeyCode.F))
            {
                ExitVeiculo();
            }

            metralhadora.SpeedBody(fisicaAviao.aceleration);
            
        }else{
            statos.inService = false;
            metralhadora.AnimationStop();
        }

        metralhadora.bulletReturn(transform.position);

        GamePlayPlayer(true);            
    }

    void ExitVeiculo(){
                
        deleySaida += 1 * Time.deltaTime;

        if (deleySaida >= 2)
        {                       
            characterSeted.statos.pilotandoVeiculo = false;
            characterSeted.statos.veiculo = null;
            characterSeted.statos.character.GetComponent<SphereCollider>().enabled = true;
            characterSeted.statos.character.GetComponent<Rigidbody>().isKinematic = false;
            characterSeted.statos.character.GetComponentInChildren<CapsuleCollider>().enabled = true;
            characterSeted.statos.character.transform.SetParent(null);
            characterSeted.statos.character.transform.localPosition = saida.position;
            characterSeted.statos.character.transform.localRotation = Quaternion.Euler(Vector3.zero); 
            deleySaida = 0;

        }

    }

    private void FixedUpdate()
    {
        GamePlayPlayer(false);
    }

    void Freios(bool frear){

        foreach (WheelCollider roda in rodas)
        {
            roda.ConfigureVehicleSubsteps(10, 10, 1000);
            
            if (frear)
                roda.brakeTorque = freio;
            else
                roda.brakeTorque = 0;
        }
    }
    
    private void RunAutopilot(Vector3 flyTarget, out float yaw, out float pitch, out float roll)
    {
        var localFlyTarget = transform.InverseTransformPoint(flyTarget).normalized * sensitivity;
        var angleOffTarget = Vector3.Angle(transform.forward, flyTarget - transform.position);

        yaw = Mathf.Clamp(localFlyTarget.x, -1f, 1f);
        pitch = -Mathf.Clamp(localFlyTarget.y, -0.5f, 1f);

        pitchFlaps = pitch;

        var agressiveRoll = Mathf.Clamp(localFlyTarget.x, -1f, 1f);

        var wingsLevelRoll = transform.right.y;

        var wingsLevelInfluence = Mathf.InverseLerp(0f, aggressiveTurnAngle, angleOffTarget);

        roll = (!fisicaAviao.NoChao) ? Mathf.Lerp(wingsLevelRoll, agressiveRoll, wingsLevelInfluence) : 0;

        rollFlaps = roll;

    }

    void GamePlayPlayer(bool update){
        
        if (update)
        {   
            fisicaAviao.Control();

            if(!buoyancyObject.underWater)           
                Flaps.FlapsControler(pitchFlaps,yaw,rollFlaps);
                
            particlesControl.AtivaParticulas(statos.hp, fisicaAviao.aceleration,pitch, buoyancyObject.underWater);

            if (rodas[0].isGrounded && rodas[1].isGrounded && rodas[2].isGrounded)
                fisicaAviao.NoChao = true;
            else
                fisicaAviao.NoChao = false;

            if(fisicaAviao.NoChao && fisicaAviao.aceleration == 0){
                Freios(true);
            }else{
                Freios(false);
            }            
                        

        }else{

            float altitude = Vector3.Distance(transform.position, new Vector3(transform.position.x, 0, transform.position.z)) + 2;

            if(characterSeted != null){
                if (characterSeted.statos.pilotandoVeiculo && characterSeted.statos.veiculo == this.gameObject)
                    hud.altitude = (int)altitude;
            }

            RaycastHit hit;
                                
            Ray raio = new Ray(transform.position, -transform.up);

            bool see = Physics.Raycast(raio, out hit, altitude);

            if (see)
            {
                float altura = Vector3.Distance(transform.position, hit.point);
                
                if(characterSeted != null){
                    if (characterSeted.statos.pilotandoVeiculo && characterSeted.statos.veiculo == this.gameObject)
                        hud.altura = (int)altura;
                }                

            }
            
            if(!buoyancyObject.underWater){
                motor.GiraElice(fisicaAviao.aceleration);            
            
                if (fisicaAviao.aceleration == 0)
                {                                    
                    Freios(true);
                }
                else
                {
                    Freios(false);               
                }

                turnTorque = turnTorqueInitial;      
                
                Vector3 giroAviao = new Vector3(turnTorque.x * pitch, turnTorque.y * yaw, -turnTorque.z * roll) * forceMult;

                rigid.AddRelativeTorque(giroAviao,ForceMode.Force);

            }else{
                
                buoyancyObject.floatingPower = Mathf.MoveTowards(buoyancyObject.floatingPower, 0 , 100 * Time.deltaTime);

                if(buoyancyObject.difference < -10){
                    if(characterSeted != null){
                        if (characterSeted.statos.pilotandoVeiculo && characterSeted.statos.veiculo == this.gameObject)
                            ExitVeiculo();
                    }
                }
            }
            

            if(characterSeted != null){
                if (characterSeted.statos.pilotandoVeiculo && characterSeted.statos.veiculo == this.gameObject)
                    hud.velocidade = (int)fisicaAviao.aceleration;
            }
            
            
            fisicaAviao.AplicaForca();                               

        }
            
    }

}
