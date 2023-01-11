using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VideoSetings
{
    public void Interagir(string nomeModulo,bool v_f,int valor,string valorString){
       
        if(nomeModulo == "Modo de Janela")
        ModoDeJanelas();
        
        if(nomeModulo == "Resolução")
        Resolution();
        
        if(nomeModulo == "Limite da taxa de quadros")
        LimiteFPS();
        
        if(nomeModulo == "Brilho")
        Brilho();
        
        if(nomeModulo == "Contraste da Interface")
        Contraste();
        
        if(nomeModulo == "Configurar Automaticamente")
        AutoConfigurar();
        
        if(nomeModulo == "Predefinições de qualidade")
        PredefinitionQuality();
        
        if(nomeModulo == "anti-aliasing")
        AntiAliasing();
        
        if(nomeModulo == "Resolução 3D")
        Resolution3D();
        
        if(nomeModulo == "Distância de Visão")
        VisionDistance();
        
        if(nomeModulo == "Sombras")
        Shadows();
        
        if(nomeModulo == "Textura")
        Textures();
        
        if(nomeModulo == "Efeitos")
        Efects();
        
        if(nomeModulo == "Pós-Processamento")
        PosProcesing();
        
        if(nomeModulo == "VSYNC")
        VSYNC();
        
        if(nomeModulo == "Distorção de Movimento")
        DistortionMovimente();
        
        if(nomeModulo == "Modo de renderização")
        RenderisatinMode();
        
        if(nomeModulo == "Exibir FPS ")
        ExibirFPS();
        
        if(nomeModulo == "Marcadores de Latência")
        MarcadoresDeLatencia();
        
        if(nomeModulo == "Baixa latência do nvidia reflex")
        NvidiaReflex();      
        
    }

    void ModoDeJanelas(){

    }

    void Resolution(){
        
    }

    void LimiteFPS(){
        
    }

    void Brilho(){
        
    }

    void Contraste(){
        
    }

    void AutoConfigurar(){
        
    }

    void PredefinitionQuality(){
        
    }

    void AntiAliasing(){
        
    }

    void Resolution3D(){

    }

    void VisionDistance(){

    }
    
    void Shadows(){

    }

    void Textures(){

    }

    void Efects(){

    }
    
    void PosProcesing(){

    }

    void VSYNC(){

    }

    void DistortionMovimente(){

    }
    
    void RenderisatinMode(){

    }

    void ExibirFPS(){

    }

    void MarcadoresDeLatencia(){

    }
    
    void NvidiaReflex(){
        
    }
}
