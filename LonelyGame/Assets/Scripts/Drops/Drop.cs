using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Drop : MonoBehaviour
{
    public Item infoDrop;
    
    Rigidbody rb;

    private void Start() {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate() {
        
        RaycastHit hit;
        Ray ray = new Ray(transform.position,-transform.up);

        bool see = Physics.Raycast(ray.origin, ray.direction,out hit, 1,1,QueryTriggerInteraction.Collide);

        if(see)
            rb.Sleep();
        else
            rb.WakeUp();

    }
}

public enum TipoItem { Arma, Explosivo, Consumivel, Material}
public enum TipoRarit { cinza, verde, azul, roxa, amarela, laranja, vermelha}
public enum TipoAmmon {Leve, Media, Pesada, Escopeta, Bazuca}

[System.Serializable]
public struct Item{
    
    public readonly string name;
    public readonly TipoItem _tipo;
    public readonly TipoRarit _rarit;
    public readonly TipoAmmon _tipoAmmon;

    public int amontMat;
    public int BulletsPesada;
    public int BulletsMedia;
    public int BulletsLeve;
    public int BulletsEscopeta;
    public int BulletsBazuka;

    public Item (Item item,int amont) : this()
    {
        name = item.name;
        _tipo = item._tipo;
        _rarit = item._rarit;
        _tipoAmmon = item._tipoAmmon;

        if(_tipo == TipoItem.Material)
            this.amontMat = amont;
        else
            this.amontMat = item.amontMat;
        
        if(_tipoAmmon == TipoAmmon.Pesada)
            this.BulletsPesada = amont;
        else
            this.BulletsPesada = item.BulletsPesada;
        
        if(_tipoAmmon == TipoAmmon.Media)
            this.BulletsMedia = amont;
        else
            this.BulletsMedia = item.BulletsMedia;
        
        if(_tipoAmmon == TipoAmmon.Leve)
            this.BulletsLeve = amont;
        else
            this.BulletsLeve = item.BulletsLeve;

        if(_tipoAmmon == TipoAmmon.Escopeta)
            this.BulletsEscopeta = amont;
        else
            this.BulletsEscopeta = item.BulletsEscopeta;
        
        if(_tipoAmmon == TipoAmmon.Bazuca)
            this.BulletsBazuka = amont;
        else
            this.BulletsBazuka = item.BulletsBazuka;

    }

}
