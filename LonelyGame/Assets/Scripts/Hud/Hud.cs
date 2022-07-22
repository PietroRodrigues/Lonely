using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Hud : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private CamControler CamControler = null;

    [Header("HUD Elements")]
    [SerializeField] private RectTransform miraVeiculo = null;
    [SerializeField] private RectTransform mousePos = null;    
    [SerializeField] private Text km;
    [SerializeField] private Text ft;
    [SerializeField] private Text m;
    [SerializeField] private Text bulletMunitionTxt;
    [SerializeField] private Text bombsMunitionTxt;
    [SerializeField] private RectTransform bar;

    [HideInInspector] public int velocidade;
    [HideInInspector] public int altura;
    [HideInInspector] public int altitude;
    
    [HideInInspector] public Camera playerCam = null;
    [SerializeField] public Transform aimTg = null;       

    [SerializeField] private float aimDistance = 500f;

    [SerializeField] private Transform mouseAim = null;

    [HideInInspector] public bool cursorVisible;

    StatosVeiculo statosVeiculo = null;
    
    private void Awake()
    {
        playerCam = Camera.main;          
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
           
        if (CamControler == null || playerCam == null)
            return;
            
        UpdateGraphics();

    }

    private void UpdateGraphics()
    {
                
        if(CamControler.characterSeted.statos.veiculo != null){         
            
            if(CamControler.characterSeted.statos.veiculo.GetComponent<AviaoControl>() != null)
                statosVeiculo = CamControler.characterSeted.statos.veiculo.GetComponent<AviaoControl>().statos;                

            miraVeiculo.gameObject.SetActive(false);
            mousePos.gameObject.SetActive(true);

            if(Input.GetKeyDown(KeyCode.K)){
            statosVeiculo.hp -= 5;
            statosVeiculo.shild -= 5;
            }

            bar.Find("Life").GetComponent<Image>().fillAmount = (statosVeiculo.hp / statosVeiculo.hpMax);
            bar.Find("Shild").GetComponent<Image>().fillAmount = (statosVeiculo.shild / statosVeiculo.shildMax);

            bulletMunitionTxt.text = statosVeiculo.bullets.ToString();
            bombsMunitionTxt.text = statosVeiculo.bombs.ToString();   

            km.text = velocidade.ToString() + " km";
            ft.text = altitude.ToString() + " ft"; 
            m.text = altura.ToString() + " m"; 

            bulletMunitionTxt.gameObject.SetActive(true);
            bombsMunitionTxt.gameObject.SetActive(true);
            km.gameObject.SetActive(true);
            ft.gameObject.SetActive(true);
            m.gameObject.SetActive(true);
                       

            if (miraVeiculo != null)
            {
                miraVeiculo.position = playerCam.WorldToScreenPoint(MiraVeiculo);
                miraVeiculo.gameObject.SetActive(miraVeiculo.position.z > 1f);
            }

            if (mousePos != null)
            {
                mousePos.position = playerCam.WorldToScreenPoint(MouseAimPos);
                mousePos.gameObject.SetActive(mousePos.position.z > 1);
            }

        }else{

            miraVeiculo.gameObject.SetActive(false);
            mousePos.gameObject.SetActive(CamControler.characterSeted.statos.armado);         

            bar.Find("Life").GetComponent<Image>().fillAmount = CamControler.characterSeted.statos.hp / CamControler.characterSeted.statos.hpMax;
            
            bar.Find("Shild").GetComponent<Image>().fillAmount = CamControler.characterSeted.statos.shild / CamControler.characterSeted.statos.shildMax;

            bulletMunitionTxt.gameObject.SetActive(false);
            bombsMunitionTxt.gameObject.SetActive(false);            
            km.gameObject.SetActive(false);
            ft.gameObject.SetActive(false);
            m.gameObject.SetActive(false);

            bulletMunitionTxt.text = "0";
            bombsMunitionTxt.text = "0";
            km.text = "0 km";
            ft.text = "0 ft";
            m.text = "0 m";
        }
    }

    public Vector3 MiraVeiculo
    {
        get
        {
            return playerCam.GetComponent<CamControler>().characterSeted.statos.veiculo == null
            ? transform.forward * aimDistance
            : (playerCam.GetComponent<CamControler>().characterSeted.statos.veiculo.transform.forward * aimDistance) + playerCam.GetComponent<CamControler>().characterSeted.statos.veiculo.transform.position;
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
                return transform.forward * aimDistance;
            }
        }
    }
        
}
