using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventario
{
   Item ItenInUse;

   public Item[] armas = new Item[6];
   public Dictionary<string, Item> bag = new Dictionary<string, Item>();

   public Item SwitchIten(int indcItem)
   {
      return armas[indcItem - 1];

   }

   public void GetDrop(bool interation, GameObject gbDrop, Transform character, Transform[] coldrins)
   {

      if (interation)
      {

         SetItem(gbDrop.GetComponent<Drop>().infoDrop);
         GameObject.Destroy(gbDrop.gameObject);

      }

   }

   public void DropItem()
   {

   }

   public void SetItem(Item info)
   {

      bool addNewItem = false;
      Item item = new Item();
      item = info;

      if (info._tipo == TipoItem.Arma)
      {


      }
      else if (info._tipo == TipoItem.Material)
      {

         addNewItem = SplitMaterialExistente(item);

      }
      else if (info._tipo == TipoItem.Consumivel)
      {

         addNewItem = SplitConsumivelExistente(item);

      }
      else if (info._tipo == TipoItem.Explosivo)
      {

      }

      if (addNewItem)
         AddItemInBag(item);


   }

   bool SplitArmaExistente(Item item)
   {

      bool addNewItem = false;

      return addNewItem;

   }

   bool SplitMaterialExistente(Item item)
   {

      bool addNewItem = false;

      if (bag.ContainsKey(item.name))
      {
         if (bag[item.name]._rarit == item._rarit)
         {
            if (bag[item.name].amont < 99)
            {
               bag[item.name].amont += item.amont;

            }
            else
               addNewItem = true;
         }
         else
            addNewItem = true;
      }
      else
         addNewItem = true;

      return addNewItem;

   }

   bool SplitConsumivelExistente(Item item)
   {

      bool addNewItem = false;

      if (bag.ContainsKey(item.name))
      {

         int amontMax = 0;

         switch (bag[item.name]._tipoAmmon)
         {
            case TipoAmmon.Leve:
               amontMax = 500;
               break;
            case TipoAmmon.Media:
               amontMax = 400;
               break;
            case TipoAmmon.Pesada:
               amontMax = 200;
               break;
            case TipoAmmon.Escopeta:
               amontMax = 300;
               break;
            case TipoAmmon.Bazuca:
               amontMax = 20;
               break;
            default:
               break;
         }

         if (bag[item.name].amont < amontMax)
         {
            bag[item.name].amont += item.amont;
         }

      }
      else
      {
         addNewItem = true;
      }

      return addNewItem;

   }

   void AddItemInBag(Item item)
   {

      bag.Add(item.name + RaritiConvertString(item), item);
        Debug.Log(item.name + RaritiConvertString(item));
   }

   string RaritiConvertString(Item item)
   {
      if(item._tipo == TipoItem.Material){  
        switch (item._rarit)
        {
            case TipoRarit.Comum:
                return " (Comum)";
            case TipoRarit.Incomum:
                return " (Incomum)";
            case TipoRarit.Raro:
                return " (Raro)";
            case TipoRarit.Epico:
                return " (Epico)";
            case TipoRarit.Lendario:
                return " (Lendario)";
            case TipoRarit.Gold:
                return " (Gold)";
            case TipoRarit.Deuses:
                return " (Deuses)";
            default:
                return "";
        }
      }else{
        return "";
      }

   }

}