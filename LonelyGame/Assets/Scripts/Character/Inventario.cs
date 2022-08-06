using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventario
{
    Item ItenInUse;

    Item[] armas = new Item[6];
    Dictionary<string, Item> bag = new Dictionary<string, Item>();

    public Item SwitchIten(int indcItem)
    {
        return armas[indcItem-1];   
    
    }

    public void GetDrop(bool interation, GameObject iten,Transform character,Transform[]coldrins){
        
        if(interation){

            iten.gameObject.SetActive(false);
            iten.gameObject.transform.SetParent(character);
            iten.gameObject.transform.localPosition = Vector3.zero;
            Drop drop = iten.GetComponent<Drop>();
            SetItem(drop.infoDrop);        

        }

    }

    public void DropItem(){

    }

    public void SetItem(Item info){

        bool addNewItem = false;

        Item item = new Item();
        item = info;  
        
        if(info._tipo == TipoItem.Arma){
           
            
        }else if(info._tipo == TipoItem.Material){          

            if(bag.ContainsKey(item.name)){
                if(bag[item.name]._rarit == item._rarit){
                    if(bag[item.name].amontMat < 99){
                        bag[item.name] = new Item(item,bag[item.name].amontMat + item.amontMat);
                                            
                    }else
                       addNewItem = true;
                }else
                   addNewItem = true;
            }else
                addNewItem = true;         

        }else if(info._tipo == TipoItem.Consumivel){

            if(bag.ContainsKey(item.name)){               
                if(bag[item.name]._tipoAmmon == TipoAmmon.Leve){
                    if(bag[item.name].BulletsLeve < 500)
                        bag[item.name] = new Item(item,bag[item.name].BulletsLeve + item.BulletsLeve);                                     
                }else  if(bag[item.name]._tipoAmmon == TipoAmmon.Media){
                    if(bag[item.name].BulletsMedia < 400)
                        bag[item.name] = new Item(item,bag[item.name].BulletsMedia + item.BulletsMedia);  
                }else  if(bag[item.name]._tipoAmmon == TipoAmmon.Pesada){
                    if(bag[item.name].BulletsPesada < 200)
                        bag[item.name] = new Item(item,bag[item.name].BulletsPesada + item.BulletsPesada);  
                }else  if(bag[item.name]._tipoAmmon == TipoAmmon.Escopeta){
                    if(bag[item.name].BulletsEscopeta < 200)
                        bag[item.name] = new Item(item,bag[item.name].BulletsEscopeta + item.BulletsEscopeta);  
                }else  if(bag[item.name]._tipoAmmon == TipoAmmon.Media){
                    if(bag[item.name].BulletsBazuka < 20)
                        bag[item.name] = new Item(item,bag[item.name].BulletsBazuka + item.BulletsBazuka);  
                }

            }else
               addNewItem = true;

        }else if(info._tipo == TipoItem.Explosivo){

        }

        if(addNewItem)
          AddItemInBag(item);

    }

    void AddItemInBag(Item item){

        bag.Add(item.name,item);

    } 

}