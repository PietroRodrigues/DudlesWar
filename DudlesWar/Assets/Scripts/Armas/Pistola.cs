using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pistola : ArmaBase
{

   Tempo tempo = new Tempo();
   bool primeiroTiro;

   public void Disparar(bool Disparar,bool CheckWall,float speedCharacter){

      if(Disparar && !CheckWall){
         if (primeiroTiro){
            AnimationParticleStart();
            Fire(speedCharacter);                 
            primeiroTiro = false;
         }
      }else{        
         tempo.Reset();
         primeiroTiro = true;
      }
   }

   public void Reload(){

   }
   
}
