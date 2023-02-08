using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventario
{
   Transform welponsBeg;
   public Bag bag;
   GameObject ItemInSelected;
   Transform[] Items;
   Transform selectedItemContainer;
   public int indc;
   
   public Inventario(Transform welponsBeg,Transform selectedItemContainer, Bag bag){
      this.welponsBeg = welponsBeg;
      this.bag = bag;
      this.Items = new Transform[welponsBeg.childCount];
      this.selectedItemContainer = selectedItemContainer;
      
      for (int i = 0; i < welponsBeg.childCount; i++)
      {     
         this.Items[i] = welponsBeg.GetChild(i);  
      }
       
   }

   public void Chooseitem(bool armado){

      int dir;

      if(Input.GetKeyDown(KeyCode.Alpha1)){
         if(Items[0].childCount != 0)
            indc = 0; 
      }else
      if(Input.GetKeyDown(KeyCode.Alpha2)){
         if(Items[1].childCount != 0)
            indc = 1; 
      }else
      if(Input.GetKeyDown(KeyCode.Alpha3)){
         if(Items[2].childCount != 0)
            indc = 2; 
      }else
      if(Input.GetKeyDown(KeyCode.Alpha4)){
         if(Items[3].childCount != 0)
            indc = 3; 
      }else
      if(Input.GetKeyDown(KeyCode.Alpha5)){
         if(Items[4].childCount != 0)
            indc = 4; 
      }
      else    
      if(Input.mouseScrollDelta.y != 0){
          
         dir = (Input.mouseScrollDelta.y > 0) ? -1 : 1;

         indc += dir;

         Limits();
         
         while (Items[indc].childCount == 0)
         {
            indc += dir;
            Limits();            
         }
      }
      
      SelectItem(indc,armado);
   }

   void SelectItem(int indc,bool armado){
      
      switch (indc)
      {
         case 0:
         ItemInSelected = bag.ArmaEnergetica.Arma.transform.GetChild(0).gameObject;
         break;
         case 1:
         ItemInSelected = bag.ArmaPequena.Arma.transform.GetChild(0).gameObject;
         break;
         case 2:
         ItemInSelected = bag.ArmaLonga.Arma.transform.GetChild(0).gameObject;
         break;
         case 3:
         ItemInSelected = bag.Consumivel_1.Arma.transform.GetChild(0).gameObject;
         break;
         case 4:
         ItemInSelected = bag.Consumivel_2.Arma.transform.GetChild(0).gameObject;
         break;
         default:
         break;
      }
      
      if(armado){
         ItemInSelected.transform.parent.SetParent(selectedItemContainer);
         ItemInSelected.transform.parent.localPosition = Vector3.zero;
         ItemInSelected.transform.parent.localEulerAngles = Vector3.zero;
      }else{
         ItemInSelected = null;
      }
      foreach (Transform item in Items)
      {
         if(ItemInSelected == null || !ItemInSelected.transform.parent.Equals(item)){
            
            item.SetParent(welponsBeg);

            if(item.gameObject.Equals(bag.ArmaEnergetica.Arma)){
               item.position = bag.ArmaEnergetica.Coldrin.position;
               item.eulerAngles = bag.ArmaEnergetica.Coldrin.eulerAngles;
            }else if(item.gameObject.Equals(bag.ArmaPequena.Arma)){
               item.position = bag.ArmaPequena.Coldrin.position;
               item.eulerAngles = bag.ArmaPequena.Coldrin.eulerAngles;
            }else if(item.gameObject.Equals(bag.ArmaLonga.Arma)){
               item.position = bag.ArmaLonga.Coldrin.position;
               item.eulerAngles = bag.ArmaLonga.Coldrin.eulerAngles;
            }else if(item.gameObject.Equals(bag.Consumivel_1.Arma)){
               item.position = bag.Consumivel_1.Coldrin.position;
               item.eulerAngles = bag.Consumivel_1.Coldrin.eulerAngles;
            }else if(item.gameObject.Equals(bag.Consumivel_2.Arma)){
               item.position = bag.Consumivel_2.Coldrin.position;
               item.eulerAngles = bag.Consumivel_2.Coldrin.eulerAngles;
            }
         }
      }
   }

   void Limits(){

      if(indc < 0){
         indc = Items.Length - 1;
      }

      if(indc > Items.Length - 1){
         indc = 0;
      }

   }

}

[System.Serializable]
public struct Bag
{
   public ArmaMento ArmaEnergetica;
   public ArmaMento ArmaPequena;
   public ArmaMento ArmaLonga;
   public ArmaMento Consumivel_1;
   public ArmaMento Consumivel_2;   
}

[System.Serializable]
public struct ArmaMento
{
   public GameObject Arma;
   public Transform Coldrin;
}