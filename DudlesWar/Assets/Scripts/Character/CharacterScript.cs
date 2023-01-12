using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterScript : MonoBehaviour
{
    [Header("Statos personagem")]
    [SerializeField] int hp;
    [SerializeField] int shild;
    [SerializeField] int sp;
    [SerializeField] float rotateSpeed;

    [Header("Propriedades de Salto")]
    [SerializeField] float jumpforce;  
    [SerializeField] float GrondCheckSize = 1f;
    [SerializeField] Transform GrondCheckPos;

    [Header("Checa Parede")]
    [SerializeField] Transform checkWall = null;
    [SerializeField] float checkWallSize = 1f;

    [Header("Propriedades para a Camera")]
    [SerializeField] public Transform TargetCamFoco;

    [Header("Variaveis basicas")]
    Rigidbody rb;
    CapsuleCollider capsule;
    Hud hud;
    [HideInInspector] public BasicStatos statosCharacter;
    CharacterFisic characterFisic;
    public GameObject MeuVeiculo;

    //Inputs 
    public InputsVar inputs;

    private void Awake() {
        rb = transform.GetComponent<Rigidbody>();
        capsule = GetComponentInChildren<CapsuleCollider>();
        statosCharacter = new BasicStatos(rb,hp,shild,sp);
        characterFisic = new CharacterFisic(rb,capsule,statosCharacter,100);

    }

    // Start is called before the first frame update
    void Start()
    {
        hud = FindObjectOfType<Hud>();
        
    }

    // Update is called once per frame
    void Update()
    {
        CharacterInputs();

        characterFisic.EntrarVeiculo(inputs.interagirInput,MeuVeiculo);

        characterFisic.Fire(inputs.fire,characterFisic.CheckWall(checkWall.position,checkWallSize));

        characterFisic.MoveSetVars(inputs.xInput,inputs.zInput,statosCharacter.speed,inputs.agaicharInput,inputs.agaicharInput,inputs.correrInput);
    }

    private void FixedUpdate() {
        
        characterFisic.Movimentation();
        characterFisic.jump(inputs.jumpInput,jumpforce,GrondCheckPos,GrondCheckSize);
    }

    private void LateUpdate() {

        //Para Animação

    }

    private void OnDrawGizmos() {

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(GrondCheckPos.position, GrondCheckSize);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(checkWall.position, checkWallSize);
        
    }

    void CharacterInputs(){
        
        if(!hud.cursorVisible && !statosCharacter.pilotandoVeiculo){
        
            inputs.xInput = Input.GetAxisRaw("Horizontal");
            inputs.zInput = Input.GetAxisRaw("Vertical");
            inputs.xMause = Input.GetAxis("Mouse X");
            inputs.yMause = Input.GetAxis("Mouse Y");
            inputs.jumpInput =  Input.GetKey(KeyCode.Space);
            inputs.reload = Input.GetKey(KeyCode.R);            
            inputs.correrInput =  Input.GetKey(KeyCode.LeftShift);     
            inputs.foco = Input.GetMouseButton(1);
            inputs.fire = Input.GetMouseButton(0);
            
            if(Input.GetKeyDown(KeyCode.X))
                inputs.armado = true;
            else if(Input.GetKeyUp(KeyCode.X))
                inputs.armado = false;

            if(Input.GetKeyDown(KeyCode.E))
                inputs.interagirInput = true;
            else if(Input.GetKeyUp(KeyCode.E))
                inputs.interagirInput = false;

            if(Input.GetKeyDown(KeyCode.LeftControl)) inputs.agaicharInput = !inputs.agaicharInput;

            if(Input.GetKeyDown(KeyCode.X)) inputs.armado = !inputs.armado;

            if(inputs.correrInput) inputs.agaicharInput = false;

            if(inputs.agaicharInput && inputs.jumpInput){
                inputs.agaicharInput = false;
                inputs.jumpInput = false;
            }

            RaycastHit hit;
            Ray ray = new Ray(Camera.main.gameObject.transform.position,Camera.main.gameObject.transform.forward);

            bool see = Physics.Raycast(ray.origin, ray.direction,out hit, 12,1 << 6,QueryTriggerInteraction.Collide);

            Debug.DrawRay(ray.origin, ray.direction,Color.red);

            if(see){
                //Pega Item no chao
                //statosCharacter.inventario.GetDrop(inputs.interagirInput, hit.collider.gameObject,transform,Coldrins);   
            }

        }else{

            inputs.xInput = 0;
            inputs.zInput = 0;
            inputs.jumpInput =  false;            
            inputs.correrInput =  false;     
            inputs.foco = false;
            inputs.agaicharInput = false;
            inputs.interagirInput = false;

        }
    }
}

public struct InputsVar{
   public float xInput;
   public float zInput;
   public float xMause;
   public float yMause;
   public bool interagirInput;
   public bool jumpInput;
   public bool agaicharInput;
   public bool armado;
   public bool correrInput;
   public bool foco;
   public bool fire;
   public bool reload;
}
