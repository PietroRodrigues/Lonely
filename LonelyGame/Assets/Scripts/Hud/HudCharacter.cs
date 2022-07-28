using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HudCharacter
{

    HudComponentes hud;    


    public HudCharacter(HudComponentes hud){
        this.hud = hud;
    }

   
    public void UpdateGraphicsCharacter(BasicStatos statosCharacter){

        hud.miraVeiculo.gameObject.SetActive(false);
        hud.mousePos.gameObject.SetActive(statosCharacter.armado);         

        hud.bar.Find("Life").GetComponent<Image>().fillAmount = statosCharacter.hp / statosCharacter.hpMax;
        
        hud.bar.Find("Shild").GetComponent<Image>().fillAmount = statosCharacter.shild / statosCharacter.shildMax;

        hud.bulletMunitionTxt.gameObject.SetActive(false);
        hud.bombsMunitionTxt.gameObject.SetActive(false);            
        hud.km.gameObject.SetActive(false);
        hud.ft.gameObject.SetActive(false);
        hud.m.gameObject.SetActive(false);

        hud.bulletMunitionTxt.text = "0";
        hud.bombsMunitionTxt.text = "0";
        hud.km.text = "0 km";
        hud.ft.text = "0 ft";
        hud.m.text = "0 m";

    }


}
