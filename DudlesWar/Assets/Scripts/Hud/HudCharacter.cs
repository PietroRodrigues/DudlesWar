using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HudCharacter
{
    HudComponentesCharacter hudCharacter;
    RectTransform[] armasEquipadas = new RectTransform[5];

    public HudCharacter(HudComponentesCharacter hudCharacter){
        
        this.hudCharacter = hudCharacter;
        this.hudCharacter.indcWelpom = 0;

        this.hudCharacter.scaleWelponsBegOpen = hudCharacter.welponsHud.localScale * 2;
        this.hudCharacter.scaleWelponsBegClosed = hudCharacter.welponsHud.localScale;

        for (int i = 0; i < hudCharacter.welponsHud.childCount; i++)
        {
            armasEquipadas[i] = hudCharacter.welponsHud.GetChild(i).GetComponent<RectTransform>();
            
        }
    }

    public void FlipWelpom(bool armado, float speedTansition){


        if(Input.mouseScrollDelta.y != 0){
    
            hudCharacter.indcWelpom += (Input.mouseScrollDelta.y > 0) ? -1 : 1;

        }

        if(hudCharacter.indcWelpom > armasEquipadas.Length - 1)
            hudCharacter.indcWelpom = 0;

        if(hudCharacter.indcWelpom < 0)
            hudCharacter.indcWelpom = armasEquipadas.Length - 1;       
        

        for (int i = 0; i < armasEquipadas.Length; i++)
        {
            armasEquipadas[i].localScale = Vector2.MoveTowards(armasEquipadas[i].localScale, (i == hudCharacter.indcWelpom)? new Vector3(1.4f,1.4f,1.4f) : Vector3.one ,speedTansition * Time.deltaTime);
        }
            

    }

    public void Reticula(bool armado){
        
        hudCharacter.reticulaBase.gameObject.SetActive(armado);
        hudCharacter.reticulaBase.position = Vector3.Lerp(hudCharacter.reticulaBase.position,Camera.main.WorldToScreenPoint(hudCharacter.MouseAimPos),0.12f);

    }

    public Vector3 MouseAimPos3D(float maxDistance){

        RaycastHit hit;
        Ray ray = new Ray(Camera.main.gameObject.transform.position,Camera.main.gameObject.transform.forward);

        bool see = Physics.Raycast(ray.origin, ray.direction,out hit, maxDistance);
        
        if(see)
            return hit.point;
        else
            return ray.direction * maxDistance;

    }


}
