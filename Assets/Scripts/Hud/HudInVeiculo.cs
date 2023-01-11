using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HudInVeiculo
{   

    HudComponentesVeiculo hud;
    
    public HudInVeiculo(HudComponentesVeiculo hud){
        this.hud = hud;
    }

    public void UpdateVeiclesGraphics(StatosVeiculo statosVeiculo){                

        if(statosVeiculo == null)
            return;

        hud.miraVeiculo.gameObject.SetActive(false);
        hud.mousePos.gameObject.SetActive(true);

        if(Input.GetKeyDown(KeyCode.K)){
            statosVeiculo.hp -= 5;
        }

        hud.km.text = statosVeiculo.velocidade.ToString() + " km";
        hud.ft.text = statosVeiculo.altitude.ToString() + " ft"; 
        hud.m.text = statosVeiculo.altura.ToString() + " m";
                        

        if (hud.miraVeiculo != null)
        {
            hud.miraVeiculo.position = Vector3.Lerp(hud.miraVeiculo.position, Camera.main.WorldToScreenPoint(hud.MiraVeiculo),0.12f);
            hud.miraVeiculo.gameObject.SetActive(hud.miraVeiculo.position.z > 1f);
        }

        if (hud.mousePos != null)
        {
            hud.mousePos.position = Vector3.Lerp(hud.mousePos.position,Camera.main.WorldToScreenPoint(hud.MouseAimPos),0.12f);
            hud.mousePos.gameObject.SetActive(hud.mousePos.position.z > 1);
        }

    }

}
