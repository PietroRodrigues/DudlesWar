using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Hud : MonoBehaviour
{    
    Mathf img;
    [HideInInspector] public CharacterScript character;

    [Header("UIs")]
    [SerializeField] GameObject UiCharacter;
    [SerializeField] GameObject UiVeiculo;

    [Header("Elementos Essenciais")]    
    [SerializeField] private float speedTansition;
    
    [Header("HUD Elements")]
    [SerializeField] public HudComponentesCharacter hudComponentesCharacter;
    [SerializeField] public HudComponentesVeiculo hudComponentesVeiculo;  

    [HideInInspector] public bool cursorVisible;

   [HideInInspector] public HudCharacter hudCharacter;
   [HideInInspector] public HudInVeiculo hudInVeiculo;
    

    private void Awake()
    {
        Application.targetFrameRate = 60;
        hudInVeiculo = new HudInVeiculo(hudComponentesVeiculo);
        hudCharacter = new HudCharacter(hudComponentesCharacter);      
    }

    private void Start() {
        character = FindObjectOfType<CharacterScript>();
    }

    private void Update()
    {   
        bool pilotando = character.statosCharacter.pilotandoVeiculo;

        UiCharacter.SetActive(!pilotando);    
        UiVeiculo.SetActive(pilotando);           

        if(Input.GetKeyDown(KeyCode.LeftAlt))
            cursorVisible = !cursorVisible;          

        if(cursorVisible)
           Cursor.lockState = CursorLockMode.None;
        else
           Cursor.lockState = CursorLockMode.Locked;

        Cursor.visible = cursorVisible;
            
        UpdateGraphics();

    }

    private void UpdateGraphics()
    {          
        if(character.statosCharacter.pilotandoVeiculo){         
            
            hudInVeiculo.UpdateVeiclesGraphics(character.MeuVeiculo.GetComponent<AviaoControl>().statosVeiculo);

        }else
        {
            hudCharacter.FlipWelpomHud(character.inventario, character.inputs.armado,speedTansition);
            hudCharacter.Reticula(character.inputs.armado);
        }
        
    }
        
}


[System.Serializable]
public struct HudComponentesCharacter{

    public float aimDistance;

    public Transform canvasTranform;
    public RectTransform welponsHud;
    public RectTransform reticulaBase;
    public Transform mouseAim;
    [HideInInspector] public int indcWelpom;
    [HideInInspector] public Vector2 scaleWelponsBegOpen;
    [HideInInspector] public Vector2 scaleWelponsBegClosed;
  

    public Vector3 MouseAimPos
    {
        get
        {         

            return (Camera.main.gameObject.transform.forward * aimDistance) + Camera.main.gameObject.transform.position;

            // if (mouseAim != null)
            // {          
            //     return mouseAim.position + (mouseAim.forward * aimDistance);
            // }
            // else
            // {
            //     return canvasTranform.forward * aimDistance;
            // }
        }
    }

}

[System.Serializable]
public struct HudComponentesVeiculo
{
    public float aimDistance;
    
    public Transform canvasTranform;
    public CharacterScript character;
    public RectTransform miraVeiculo;
    public RectTransform mousePos;
    public Transform mouseAim;

    public Text km;
    public Text ft;
    public Text m;

    public Vector3 MiraVeiculo
    {
        get
        {
            return character.MeuVeiculo == null
            ? canvasTranform.forward * aimDistance
            : (character.MeuVeiculo.gameObject.transform.forward * aimDistance) + character.MeuVeiculo.gameObject.transform.position;
        }
    }
    
    public Vector3 MouseAimPos
    {
        get
        {           
            if (mouseAim != null)
            {          
                return mouseAim.position + (mouseAim.forward * aimDistance);
            }
            else
            {
                return canvasTranform.forward * aimDistance;
            }
        }
    }
}

[System.Serializable]
public struct ItemImg{

    public string nome;
    public Sprite img;    
}


