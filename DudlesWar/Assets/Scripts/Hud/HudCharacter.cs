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

    public void FlipWelpomHud(Inventario inventario,bool armado, float speedTansition){


        int indc = inventario.indc;     


        //Hud
        for (int i = 0; i < armasEquipadas.Length; i++)
        {
            armasEquipadas[i].localScale = Vector2.MoveTowards(armasEquipadas[i].localScale, (i == indc)? new Vector3(1.4f,1.4f,1.4f) : Vector3.one ,speedTansition * Time.deltaTime);
        }
            

    }

    public void Reticula(bool armado){
        
        hudCharacter.reticulaBase.gameObject.SetActive(armado);
        hudCharacter.reticulaBase.position = Vector3.Lerp(hudCharacter.reticulaBase.position,Camera.main.WorldToScreenPoint(hudCharacter.MouseAimPos),0.12f);

    }

}
