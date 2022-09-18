using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemViewer : MonoBehaviour{

    [HideInInspector] public Item itemInfo;
    [HideInInspector] public Sprite raridadeImag;
    [HideInInspector] public Sprite itemSprit;

    public Image imgRarit;
    public Image imgItem;
    public Text amontTxt;

    public void SetHud(){
        this.gameObject.name = itemInfo.name;
        imgRarit.sprite = ApplicaFundoRaridade();
        imgItem.sprite = ApplicaItemImagem();
        amontTxt.text = "x" + itemInfo.amont.ToString();
        
        if(itemInfo.amont <= 0){
            this.gameObject.SetActive(false);
        }else
            this.gameObject.SetActive(true);

    }

    Sprite ApplicaFundoRaridade(){

        HudComponentes hud = gameObject.GetComponentInParent<Hud>().hudComponentes;
        
        switch (itemInfo._rarit)
        {
            case TipoRarit.Comum:
                return hud.raridadesImag[0];
            case TipoRarit.Incomum:
                return hud.raridadesImag[1];
            case TipoRarit.Raro:
                return hud.raridadesImag[2];
            case TipoRarit.Epico:
                return hud.raridadesImag[3];
            case TipoRarit.Lendario:
                return hud.raridadesImag[4];
            case TipoRarit.Gold:
                return hud.raridadesImag[5];
            case TipoRarit.Deuses:
                return hud.raridadesImag[6];
            default:
                return hud.raridadesImag[0];                 
        }             

    }

    Sprite ApplicaItemImagem(){

        Sprite img = null;
        HudComponentes hud = gameObject.GetComponentInParent<Hud>().hudComponentes;

        foreach (ItemImg itemImg in hud.itemImg)
        {
            if(itemImg.nome == itemInfo.name){
                img = itemImg.img;
            }
        }

        return img;

    }

}

