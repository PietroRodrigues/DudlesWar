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
    [SerializeField] GameObject aimTarget;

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
    [HideInInspector] public CharacterMecanic characterMecanic;

    [Header("Componentes do personagem")]
    public GameObject hendWelpon;
    public GameObject MeuVeiculo;

    [Header("Componentes de Animação")]
    [HideInInspector] public CharacterAnimation characterAnimation;
    [SerializeField] RigConstrans rigConstrans;
    public Transform henzRig;
    public Transform[] coudrinsRig;

    //Inputs 
    public InputsVar inputs;

    private void Awake() {
        rb = transform.GetComponent<Rigidbody>();
        capsule = GetComponentInChildren<CapsuleCollider>();
        statosCharacter = new BasicStatos(rb,hp,shild,sp);
        characterFisic = new CharacterFisic(rb,capsule,statosCharacter,100);
        characterMecanic = new CharacterMecanic(this.gameObject,statosCharacter,hendWelpon);
        characterAnimation = new CharacterAnimation(rigConstrans,statosCharacter,hendWelpon,aimTarget,henzRig,coudrinsRig);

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

        #region CharacterFisics

            bool wallFront = characterFisic.CheckWall(checkWall,checkWallSize);

            characterFisic.MoveSetVars(inputs.xInput,inputs.zInput,statosCharacter.speed,inputs.agaicharInput,inputs.agaicharInput,inputs.correrInput);

        #endregion

        #region CharacterMecanics
            
            characterMecanic.EntrarVeiculo(inputs.interagirInput,MeuVeiculo);
            
            if(statosCharacter.armado){
                characterMecanic.PullTrigger(inputs.disparar,wallFront,statosCharacter.speed);
            }

        #endregion

        #region CharacterAnimation

            characterAnimation.AimTarget(hud.hudCharacter);

            characterAnimation.DrawWeapon(inputs.armado);

            characterAnimation.KeepWeapon(inputs.armado);

        #endregion
       
    }

    private void FixedUpdate() {
        if(!statosCharacter.pilotandoVeiculo){
        characterFisic.Movimentation();
        characterFisic.jump(inputs.jumpInput,jumpforce,GrondCheckPos,GrondCheckSize);
        }
    }

    private void LateUpdate() {

        characterAnimation.AnimatonMoveArmado(inputs.xInput,inputs.zInput);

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
            inputs.disparar = Input.GetMouseButton(0);

            if(Input.GetMouseButtonDown(1))
                inputs.foco = true;
            else if(Input.GetMouseButtonUp(1) || inputs.jumpInput)
                inputs.foco = false;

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

            //if(){
                //Pega Item no chao
                //statosCharacter.inventario.GetDrop(inputs.interagirInput, hit.collider.gameObject,transform,Coldrins);   
            //}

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
   public bool disparar;
   public bool reload;
}
