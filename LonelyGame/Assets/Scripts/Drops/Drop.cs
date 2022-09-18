using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Drop : MonoBehaviour
{
   public Item infoDrop;

   Rigidbody rb;

   private void Start()
   {
      rb = GetComponent<Rigidbody>();
   }

   private void FixedUpdate()
   {

      RaycastHit hit;
      Ray ray = new Ray(transform.position, -transform.up);

      bool see = Physics.Raycast(ray.origin, ray.direction, out hit, 1, 1, QueryTriggerInteraction.Collide);

      if (see)
         rb.Sleep();
      else
         rb.WakeUp();

   }
}

public enum TipoItem { Arma, Explosivo, Consumivel, Material }
public enum TipoRarit { Comum, Incomum, Raro, Epico, Lendario, Gold, Deuses }
public enum TipoAmmon { Leve, Media, Pesada, Escopeta, Bazuca }

[System.Serializable]
public class Item
{
   public string name;
   public TipoItem _tipo;
   public TipoRarit _rarit;
   public TipoAmmon _tipoAmmon;
   public int amont;

   public Item(){

   }

   public Item(Item item, int amont) : this()
   {
      name = item.name;
      _tipo = item._tipo;
      _rarit = item._rarit;
      _tipoAmmon = item._tipoAmmon;
      this.amont = amont;

   }

}
