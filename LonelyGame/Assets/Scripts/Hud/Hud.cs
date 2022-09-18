using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Hud : MonoBehaviour
{    
    Mathf img; 

    [Header("HUD Elements")]
    [SerializeField] private float speedTrasationUI = 1;

    [SerializeField] public HudComponentes hudComponentes;

    [HideInInspector] public Camera playerCam = null;   

    [HideInInspector] public bool cursorVisible;

    HudInventario hudInventario;
    HudCharacter hudCharacter;
    HudInVeiculo hudInVeiculo;
    
    private void Awake()
    {
        playerCam = Camera.main;
        hudInventario = new HudInventario(hudComponentes);
        hudCharacter = new HudCharacter(hudComponentes);
        hudInVeiculo = new HudInVeiculo(hudComponentes);
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.LeftAlt))
            cursorVisible = !cursorVisible;          

        if(cursorVisible)
           Cursor.lockState = CursorLockMode.None;
        else
           Cursor.lockState = CursorLockMode.Locked;

        Cursor.visible = cursorVisible;
           
        if (hudComponentes.camControler == null || playerCam == null)
            return;
            
        UpdateGraphics();

    }

    private void UpdateGraphics()
    {

        if(hudComponentes.camControler.characterSeted != null){        
            if(hudComponentes.camControler.characterSeted.statosCharacter.veiculo != null){         
                
                hudInVeiculo.UpdateVeiclesGraphics(hudComponentes.camControler.characterSeted.statosCharacter.statosVeiculo);

            }else{

                hudCharacter.UpdateGraphicsCharacter(hudComponentes.camControler.characterSeted.statosCharacter);
                
                hudInventario.FlipWelpom(hudComponentes.camControler.characterSeted.GetComponent<CharacterScript>().inputs.armado,speedTrasationUI);

                if(Input.GetKeyDown(KeyCode.J)){
                    hudComponentes.camControler.characterSeted.statosCharacter.inventario.bag["Munição Pesada"].amont--;
                }
                
                hudInventario.AttInventarioHud(hudComponentes.camControler.characterSeted.statosCharacter.inventario);
                hudInventario.OpenBeg(cursorVisible,speedTrasationUI);


            }
        }
    }
        
}


[System.Serializable]
public struct HudComponentes{

    public float aimDistance;

    public CamControler camControler;
    public Transform canvasTranform;
    public Transform mouseAim;

    public RectTransform miraVeiculo;
    public RectTransform mousePos;

    public RectTransform bar;

    public RectTransform welponsHud;
    [HideInInspector] public Vector2 scaleWelponsBegOpen;
    [HideInInspector] public Vector2 scaleWelponsBegClosed;

    public RectTransform bag;
    public RectTransform begPosOpen;
    [HideInInspector] public  Vector2 begPosClosed;

    [HideInInspector] public bool begOpen;
    [HideInInspector] public int indcWelpom;
    
    public Text bulletMunitionTxt;
    public Text bombsMunitionTxt;

    public Text km;
    public Text ft;
    public Text m;

    public RectTransform conteudo;
    public GameObject itemViewer;
    public Sprite[] raridadesImag;

    public ItemImg[] itemImg;

    public Vector3 MiraVeiculo
    {
        get
        {
            return camControler.characterSeted.statosCharacter.veiculo == null
            ? canvasTranform.forward * aimDistance
            : (camControler.characterSeted.statosCharacter.veiculo.transform.forward * aimDistance) + camControler.characterSeted.statosCharacter.veiculo.transform.position;
        }
    }
    
    public Vector3 MouseAimPos
    {
        get
        {           
            if (mouseAim != null)
            {          
                return mouseAim.position + (mouseAim.forward * aimDistance);
            }
            else
            {
                return canvasTranform.forward * aimDistance;
            }
        }
    }

}

[System.Serializable]
public struct ItemImg{

    public string nome;
    public Sprite img;    
}


