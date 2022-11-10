using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;
using PlayEveryWare.EpicOnlineServices;

public class Hud : MonoBehaviour
{    
    Mathf img; 

    [Header("HUD Elements")]

    [SerializeField] public HudComponentes hudComponentes;

    [HideInInspector] public Camera playerCam = null;   

    [HideInInspector] public bool cursorVisible;

    [SerializeField] private Button serverBtn;

    [SerializeField] private Button hostBtn;
    
    [SerializeField] private Button clientBtn;

    HudInVeiculo hudInVeiculo;
    

    private void Awake()
    {
        Application.targetFrameRate = 60;
        playerCam = Camera.main;
        hudInVeiculo = new HudInVeiculo(hudComponentes);        
    }

     private void Start() {
        
        serverBtn.onClick.AddListener( () => {
           NetworkManager.Singleton.StartServer();
        });

        hostBtn.onClick.AddListener( () => {
          NetworkManager.Singleton.StartHost();
        });

        clientBtn.onClick.AddListener( () => {
           NetworkManager.Singleton.StartClient();
        });
    }

    private void Update()
    {           

        if(Input.GetKeyDown(KeyCode.LeftAlt))
            cursorVisible = !cursorVisible;          

        if(cursorVisible)
           Cursor.lockState = CursorLockMode.None;
        else
           Cursor.lockState = CursorLockMode.Locked;

        Cursor.visible = cursorVisible;
           
        if (hudComponentes.camControler == null || playerCam == null)
            return;
            
        UpdateGraphics();

    }

    private void UpdateGraphics()
    {          
        if(hudComponentes.camControler.aviao != null){             
            
            hudInVeiculo.UpdateVeiclesGraphics(hudComponentes.camControler.aviao.statosVeiculo);

        }
        
    }
        
}


[System.Serializable]
public struct HudComponentes{

    public float aimDistance;

    public CamControler camControler;
    public Transform canvasTranform;
    public Transform mouseAim;

    public RectTransform miraVeiculo;
    public RectTransform mousePos;

    public RectTransform bar;

    //public RectTransform welponsHud;
    //[HideInInspector] public Vector2 scaleWelponsBegOpen;
    //[HideInInspector] public Vector2 scaleWelponsBegClosed;

    //public RectTransform bag;
    //public RectTransform begPosOpen;
    //[HideInInspector] public  Vector2 begPosClosed;

    //[HideInInspector] public bool begOpen;
    //[HideInInspector] public int indcWelpom;
    
    //public Text bulletMunitionTxt;
    //public Text bombsMunitionTxt;

    public Text km;
    public Text ft;
    public Text m;

    //public RectTransform conteudo;
    //public GameObject itemViewer;
    //public Sprite[] raridadesImag;

    //public ItemImg[] itemImg;

    public Vector3 MiraVeiculo
    {
        get
        {
            return camControler.aviao == null
            ? canvasTranform.forward * aimDistance
            : (camControler.aviao.gameObject.transform.forward * aimDistance) + camControler.aviao.gameObject.transform.position;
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

//[System.Serializable]
//public struct ItemImg{

    //public string nome;
    //public Sprite img;    
//}


