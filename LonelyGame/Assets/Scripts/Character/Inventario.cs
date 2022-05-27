using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventario
{
    GameObject ItenInUse = null;

    public GameObject ArmaPesada = null;
    public GameObject ArmaMedia = null;
    public GameObject ArmaLeve = null;
    public GameObject ArmaArremeco = null;
    public GameObject Kits = null;

    public int BulletsPesada = 0;
    public int BulletsMedia = 0;
    public int BulletsLeve = 0;
    public int BulletsArremeco = 0;
    public int Bulletskits = 0;

    public GameObject SwitchIten(int indcItem)
    {
        if(indcItem == 1){
            ItenInUse = ArmaLeve;
        }else if(indcItem == 2){
            ItenInUse = ArmaMedia;            
        }else if(indcItem == 3){
            ItenInUse = ArmaPesada;
        }else if(indcItem == 4){
            ItenInUse = ArmaArremeco;            
        }else if(indcItem == 5){
            ItenInUse = Kits;
        }

        return ItenInUse;
    }

    public void GetDrop(bool interation, GameObject iten,Transform character,Transform[]coldrins){
        
        if(interation){

            iten.gameObject.SetActive(false);
            iten.gameObject.transform.SetParent(character);
            iten.gameObject.transform.localPosition = Vector3.zero;
            Drop drop = iten.GetComponent<Drop>();

            switch (drop.tipoItem)
            {
                case Drop.TipoItem.ArmaPesada:
                    ArmaPesada = drop.armaAsset;
                    BulletsPesada += drop.bullets;
                    drop.bullets = 0;
                    AddArmaInColdrin((int)Drop.TipoItem.ArmaPesada,coldrins,drop);
                break;
                case Drop.TipoItem.ArmaMedia:
                    ArmaMedia = drop.armaAsset;
                    BulletsMedia += drop.bullets;
                    drop.bullets = 0;
                    AddArmaInColdrin((int)Drop.TipoItem.ArmaMedia,coldrins,drop);
                break;
                case Drop.TipoItem.ArmaLeve:
                    ArmaLeve = drop.armaAsset;
                    BulletsLeve += drop.bullets;
                    drop.bullets = 0;
                    AddArmaInColdrin((int)Drop.TipoItem.ArmaLeve,coldrins,drop);
                break;
                case Drop.TipoItem.ArmaArremeco:
                    ArmaArremeco = drop.armaAsset;
                    BulletsArremeco += drop.bullets;
                    drop.bullets = 0;
                    AddArmaInColdrin((int)Drop.TipoItem.ArmaArremeco,coldrins,drop);
                break;
                case Drop.TipoItem.Kits:
                    Kits = drop.armaAsset;
                    Bulletskits += drop.bullets;
                    drop.bullets = 0;
                    AddArmaInColdrin((int)Drop.TipoItem.Kits,coldrins,drop);
                break;
                default:
                break;
            }            

        }

    }

    void AddArmaInColdrin(int indc, Transform[] Coldrins, Drop drop){
        
        drop.armaAsset.transform.SetParent(Coldrins[indc].transform);
        drop.armaAsset.transform.localPosition = Vector3.zero;
        drop.armaAsset.transform.localRotation = Quaternion.Euler(Vector3.zero);
        drop.armaAsset.SetActive(true);

    }


    public void DropItem(){

    }

}
