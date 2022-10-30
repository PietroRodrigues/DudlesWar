using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamControler : MonoBehaviour
{

    public AviaoControl aviao;
    [Range(1,100)][SerializeField]
    float SpeedCamSwith = 5;
    [SerializeField]
    float mouseSensivity = 8;
    
    // Character
    Vector2 pithMinMax = new Vector2(-40, 85);

    // Veiculo
    [SerializeField] 
    float camDistance = 30;
    [SerializeField] 
    float camAltura = 2;
    [SerializeField] 
    float camPan = 0;

    //variaveis reutilizaveis;
    Hud hud;
    float camDistanceCx;
    float camAlturaCx;
    float camPanCx;
    Vector3 rotationSmoothSpeed;
    float rotationSmoothTime = 0.12f;
    RaycastHit hit;
    Vector3 rotationAtual;
    Vector3 tgCam;

    float yaw;
    float pitch;

    void Awake(){
        camPanCx = camPan;
        camAlturaCx = camAltura;
        camDistanceCx = camDistance;
    }

    void Start(){

        hud = FindObjectOfType<Hud>();

    }
    
    void Update() {
        
        if(aviao != null)
        CamFoco(Input.GetMouseButton(1));
        if(aviao != null)
        InvertSide(Input.GetKeyDown(KeyCode.X));

    }

    void LateUpdate()
    {
        if(aviao != null)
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

    float CamDistance(){

        camDistance = Mathf.MoveTowards(camDistance,camDistance,SpeedCamSwith * Time.deltaTime);

        return camDistance;
       
    }

    float CamAltura(){

        camAltura = Mathf.MoveTowards(camAltura,camAltura,SpeedCamSwith * Time.deltaTime);

        return camAltura;

    }

    float CamPan(){

        camPan = Mathf.MoveTowards(camPan,camPan,(SpeedCamSwith/4) * Time.deltaTime);

        return camPan;
    }

    Vector3 CamPos(){
      
        tgCam = aviao.GetComponent<ObjCameraSetings>().TgCam.position;

        Vector3 distance =  transform.forward * CamDistance();

        Vector3 altura =  transform.up * CamAltura();

        Vector3 pam =  transform.right * CamPan();

        Vector3 camPos = (tgCam + altura) - (distance + pam);

        return camPos;

    }

    Vector3 CamColider(){
        
        Vector3 pos = Vector3.zero;
        Vector3 camPos = CamPos();
        
        bool see = Physics.Linecast(tgCam,camPos, out hit,1,QueryTriggerInteraction.Ignore);

        if(see){
            pos = hit.point + (tgCam - camPos) * 0.1f;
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
            GetComponent<Camera>().fieldOfView = Mathf.Lerp(GetComponent<Camera>().fieldOfView, 20f, 0.1f);
        }else{
            GetComponent<Camera>().fieldOfView = Mathf.Lerp(GetComponent<Camera>().fieldOfView, 50f, 0.1f);
        }
    }

    public void InvertSide(bool inputDown){
        
        if(inputDown){
            if(camPan > 0)
                camPanCx = -camPanCx;
            else if(camPan < 0)
                camPanCx = Mathf.Abs(camPanCx);
        }
    }

}
