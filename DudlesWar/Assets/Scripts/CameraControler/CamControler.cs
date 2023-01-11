using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamControler : MonoBehaviour
{   

    [SerializeField] Camera mainCam;

    [HideInInspector] public CharacterScript character;
    [Range(1,100)][SerializeField]
    float SpeedCamSwith = 5;
    [SerializeField]
    float mouseSensivity = 8;
    [Range(0,1)][SerializeField]
    float pLerp = 0.12f;
    [Range(0,1)][SerializeField]
    float rLerp = 0.12f;
    [Range(10,80)][SerializeField]
    float fieldOfView = 40f;
    
    //Character
    [SerializeField] 
    float camDistance = 4;
    [SerializeField] 
    float camAltura = 0;
    [SerializeField] 
    float camPan = -0.35f;
    [SerializeField] 
    Vector2 pithMinMax = new Vector2(-40, 85);

    // Veiculo
    [SerializeField] 
    float camDistanceVeiculo = 30;
    [SerializeField] 
    float camAlturaVeiculo = 2;
    [SerializeField] 
    float camPanVeiculo = 0;

    //variaveis reutilizaveis;
    Hud hud;
    float camDistanceCx;
    float camAlturaCx;
    float camPanCx;
    Vector3 rotationSmoothSpeed;
    float rotationSmoothTime = 0.12f;
    RaycastHit hit;
    Vector3 rotationAtual;
    [SerializeField] Transform foco;
    [SerializeField] Transform root;

    float yaw;
    float pitch;

    void Awake(){
        camPanCx = camPan;
        camAlturaCx = camAltura;
        camDistanceCx = camDistance;
    }

    void Start(){

        hud = FindObjectOfType<Hud>();
        character = FindObjectOfType<CharacterScript>();

    }
    
    void Update() {
             
        if(!character.statosCharacter.pilotandoVeiculo){
            root.SetParent(character.TargetCamFoco);
            root.localPosition = Vector3.zero;
            root.eulerAngles = Vector3.zero;
        }else{
            root.SetParent(character.statosCharacter.veiculo.GetComponent<ObjCameraSetings>().TgCam);
            root.localPosition = Vector3.zero;
            root.eulerAngles = Vector3.zero;
        }     
       
        CamFoco(Input.GetMouseButton(1));
        InvertSide(Input.GetKeyDown(KeyCode.X));        

    }

    void LateUpdate()
    {
       CamAplicaPosRot();
    }

    Vector3 CamRotationOrbital(float eixoX, float eixoY){

        if(!hud.cursorVisible){
            
            yaw += eixoX * mouseSensivity;
            pitch -= eixoY * mouseSensivity;
            pitch = Mathf.Clamp(pitch , pithMinMax.x ,pithMinMax.y);
         
            rotationAtual = Vector3.SmoothDamp(rotationAtual, new Vector3(pitch,yaw),ref rotationSmoothSpeed,rotationSmoothTime);

        }

        return rotationAtual;
    }

    float CamDistance(bool estadoCharacter){

        if(!estadoCharacter)
            camDistance = Mathf.MoveTowards(camDistance,camDistanceCx,SpeedCamSwith * Time.deltaTime);
        else
            camDistance = Mathf.MoveTowards(camDistance,camDistanceVeiculo,SpeedCamSwith * Time.deltaTime);

        return camDistance;
       
    }

    float CamAltura(bool estadoCharacter){

        if(!estadoCharacter)
            camAltura = Mathf.MoveTowards(camAltura,camAlturaCx,SpeedCamSwith * Time.deltaTime);
        else
            camAltura = Mathf.MoveTowards(camAltura,camAlturaVeiculo,SpeedCamSwith * Time.deltaTime);

        return camAltura;

    }

    float CamPan(bool estadoCharacter){

        if(character.statosCharacter.armado){

            if(!estadoCharacter)
                camPan = Mathf.MoveTowards(camPan,camPanCx,(SpeedCamSwith/4) * Time.deltaTime);
            else
                camPan = Mathf.MoveTowards(camPan,camPanVeiculo,(SpeedCamSwith/4) * Time.deltaTime);

        }else{
            camPan = Mathf.MoveTowards(camPan,0,(SpeedCamSwith/4) * Time.deltaTime);
        }

        return camPan;
    }

    Vector3 CamPos(){

        if(character == null){
            return Vector3.zero;
        }

        Vector3 distance =  transform.forward * CamDistance(character.statosCharacter.pilotandoVeiculo);

        Vector3 altura =  transform.up * CamAltura(character.statosCharacter.pilotandoVeiculo);

        Vector3 pam =  transform.right * CamPan(character.statosCharacter.pilotandoVeiculo);

        Vector3 camPos = (foco.position + altura) - (distance + pam);

        return camPos;

    }

    Vector3 CamColider(){
        
        Vector3 pos = Vector3.zero;
        Vector3 camPos = CamPos();
        
        bool see = Physics.Linecast(foco.position,camPos, out hit,1,QueryTriggerInteraction.Ignore);

        if(see){
            pos = hit.point + (foco.position - camPos) * 0.1f;
        }else{
            pos = camPos;
        }
        
        return pos;

    }

    void CamAplicaPosRot(){
       
        transform.localEulerAngles = CamRotationOrbital(Input.GetAxis("Mouse X"),Input.GetAxis("Mouse Y"));

        transform.position = CamColider();   
        
    }

    public void CamFoco(bool inputPress){

        if(inputPress){
            mainCam.fieldOfView = Mathf.Lerp( mainCam.fieldOfView, 20, 0.1f);
        }else{
            mainCam.fieldOfView = Mathf.Lerp(mainCam.fieldOfView, fieldOfView, 0.1f);
        }
    }

    public void InvertSide(bool inputDown){
        
        if(inputDown){
            if(camPanVeiculo > 0)
                camPanCx = -camPanCx;
            else if(camPanVeiculo < 0)
                camPanCx = Mathf.Abs(camPanCx);
        }
    }

}
