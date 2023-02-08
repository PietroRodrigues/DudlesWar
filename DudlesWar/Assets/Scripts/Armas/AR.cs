using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AR : ArmaBase
{

    Tempo tempo = new Tempo();
    bool primeiroTiro;    

   public void Disparar(bool Disparar,bool CheckWall,float speedCharacter){
       
      if(Disparar && !CheckWall){
         if (tempo.CronometroPorMileseg(100) || primeiroTiro){
            AnimationParticleStart();
            Fire(speedCharacter);                 
            primeiroTiro = false;
         }
      }else{        
         AnimationParticleStop();
         tempo.Reset();
         primeiroTiro = true;
      }
   }

   public void Reload(){

   }
}
