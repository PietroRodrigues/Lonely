using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HudInVeiculo
{   

    HudComponentes hud;
    
    public HudInVeiculo(HudComponentes hud){
        this.hud = hud;
    }

    public void UpdateVeiclesGraphics(StatosVeiculo statosVeiculo){                

        hud.miraVeiculo.gameObject.SetActive(false);
        hud.mousePos.gameObject.SetActive(true);

        if(Input.GetKeyDown(KeyCode.K)){
        statosVeiculo.hp -= 5;
        statosVeiculo.shild -= 5;
        }

        hud.bar.Find("Life").GetComponent<Image>().fillAmount = (statosVeiculo.hp / statosVeiculo.hpMax);
        hud.bar.Find("Shild").GetComponent<Image>().fillAmount = (statosVeiculo.shild / statosVeiculo.shildMax);

        hud.bulletMunitionTxt.text = statosVeiculo.bullets.ToString();
        hud.bombsMunitionTxt.text = statosVeiculo.bombs.ToString();   

        hud.km.text = statosVeiculo.velocidade.ToString() + " km";
        hud.ft.text = statosVeiculo.altitude.ToString() + " ft"; 
        hud.m.text = statosVeiculo.altura.ToString() + " m"; 

        hud.bulletMunitionTxt.gameObject.SetActive(true);
        hud.bombsMunitionTxt.gameObject.SetActive(true);
        hud.km.gameObject.SetActive(true);
        hud.ft.gameObject.SetActive(true);
        hud.m.gameObject.SetActive(true);
                

        if (hud.miraVeiculo != null)
        {
            hud.miraVeiculo.position = Camera.main.WorldToScreenPoint(hud.MiraVeiculo);
            hud.miraVeiculo.gameObject.SetActive(hud.miraVeiculo.position.z > 1f);
        }

        if (hud.mousePos != null)
        {
            hud.mousePos.position = Camera.main.WorldToScreenPoint(hud.MouseAimPos);
            hud.mousePos.gameObject.SetActive(hud.mousePos.position.z > 1);
        }

    }

}
