using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HudInventario
{
    
    public HudComponentes hud;
    RectTransform[] armasEquipadas = new RectTransform[6];
  
    public HudInventario (HudComponentes hud){

        this.hud = hud;
        this.hud.indcWelpom = 0;
        this.hud.begPosClosed = hud.bag.position;
        
        this.hud.scaleWelponsBegOpen = hud.welponsHud.localScale * 2;
        this.hud.scaleWelponsBegClosed = hud.welponsHud.localScale;

        for (int i = 0; i < hud.welponsHud.childCount; i++)
        {
            armasEquipadas[i] = hud.welponsHud.GetChild(i).GetComponent<RectTransform>();
            
        }

    }

    public void AttInventarioHud(Inventario inventario){        

        if(inventario.bag.Count > hud.conteudo.childCount){
        
            GameObject itemViewer = GameObject.Instantiate(hud.itemViewer);
            itemViewer.GetComponent<RectTransform>().SetParent(hud.conteudo);
            itemViewer.GetComponent<RectTransform>().localPosition = Vector2.zero; 

        }else{

            foreach (RectTransform itemHud in hud.conteudo)
            { 
                if(itemHud.GetComponent<ItemViewer>().itemInfo.name == ""){
                    foreach (string key in inventario.bag.Keys)
                    {
                        itemHud.GetComponent<ItemViewer>().itemInfo = inventario.bag[key];

                    }
                }

                itemHud.GetComponent<ItemViewer>().SetHud();
                
            }

        }    
       
    }

    public void OpenBeg(bool openInvetare , float speedTansition){
        
        hud.bag.gameObject.SetActive(openInvetare);
        
        hud.welponsHud.localScale = Vector2.MoveTowards(hud.welponsHud.localScale, (openInvetare)?hud.scaleWelponsBegOpen:hud.scaleWelponsBegClosed , speedTansition * Time.deltaTime);

        hud.begOpen = openInvetare;     

    }

    public void FlipWelpom(bool armado, float speedTansition){
        
        if(!hud.begOpen){

            if(Input.mouseScrollDelta.y != 0){
        
                hud.indcWelpom += (Input.mouseScrollDelta.y > 0) ? 1 : -1;

            }

            if(hud.indcWelpom > armasEquipadas.Length - 1)
                hud.indcWelpom = 0;

            if(hud.indcWelpom < 0)
                hud.indcWelpom = armasEquipadas.Length - 1;       
           

            for (int i = 0; i < armasEquipadas.Length; i++)
            {
                armasEquipadas[i].localScale = Vector2.MoveTowards(armasEquipadas[i].localScale, (i == hud.indcWelpom)? new Vector3(1.4f,1.4f,1.4f) : Vector3.one ,speedTansition * Time.deltaTime);
            }
            
           
        }else{
            for (int i = 0; i < armasEquipadas.Length; i++)
            {
                armasEquipadas[i].localScale = Vector2.MoveTowards( armasEquipadas[i].localScale,Vector3.one ,speedTansition * Time.deltaTime);
            }
        }

    }

}