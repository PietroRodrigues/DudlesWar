using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pistola : ArmaBase
{
   bool primeiroTiro;

   public void Disparar(bool Disparar,bool CheckWall,float speedCharacter){

      if(Disparar && !CheckWall){
         if (primeiroTiro){
            AnimationParticleStart();
            Fire(speedCharacter);                 
            primeiroTiro = false;
         }
      }else{        
         primeiroTiro = true;
      }
   }

   public void Reload(){

   }
   
}
