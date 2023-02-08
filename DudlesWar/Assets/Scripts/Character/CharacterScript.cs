using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;


public class CharacterScript : MonoBehaviour
{
    [Header("Statos personagem")]
    [SerializeField] int hp;
    [SerializeField] int shild;
    [SerializeField] int sp;
    [SerializeField] float rotateSpeed;
    public Inventario inventario;

    [Header("Propriedades de Salto")]
    [SerializeField] float jumpforce;  
    [SerializeField] float GrondCheckSize = 1f;
    [SerializeField] Transform GrondCheckPos;
    [SerializeField] Transform aimTarget;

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
    public GameObject SelectedWelpon;
    public Transform welponsBag;
    public GameObject MeuVeiculo;
    [SerializeField] Bag bag;

    [Header("Componentes de Animação")]
    [HideInInspector] public CharacterAnimation characterAnimation;    
    [SerializeField] Animator animatorCharacter;
    [SerializeField] RigBuilder rigBuilder;

    //Inputs 
    public InputsVar inputs;

    private void Awake() {
        rb = transform.GetComponent<Rigidbody>();
        capsule = GetComponentInChildren<CapsuleCollider>();
        statosCharacter = new BasicStatos(rb,hp,shild,sp);
        inventario = new Inventario(welponsBag,SelectedWelpon.transform,bag);
        characterAnimation = new CharacterAnimation(statosCharacter,animatorCharacter,aimTarget,rigBuilder);
        characterFisic = new CharacterFisic(rb,capsule,statosCharacter,aimTarget,characterAnimation,100);
        characterMecanic = new CharacterMecanic(this.gameObject,statosCharacter,SelectedWelpon,inventario);        
    }

    // Start is called before the first frame update
    void Start()
    {
        hud = FindObjectOfType<Hud>();        
    }

    private void FixedUpdate() {    

        if(!statosCharacter.pilotandoVeiculo){
             #region CharacterFisics
                
                characterFisic.MoverCharacterAWSD(inputs.xInput,inputs.zInput,statosCharacter.speed,inputs.agaicharInput,inputs.agaicharInput,inputs.correrInput);              

                characterFisic.jump(inputs.jumpInput,jumpforce,GrondCheckPos,GrondCheckSize);
            
            #endregion
        }
    }

    // Update is called once per frame
    void Update()
    {                
        CharacterInputs();

        bool wallFront = characterFisic.CheckWall(checkWall,checkWallSize);

        #region CharacterMecanics

            characterMecanic.EntrarVeiculo(inputs.interagirInput,MeuVeiculo);
            characterMecanic.PegarDrop(inputs.interagirInput);
            characterMecanic.FliparItem(statosCharacter.armado);
            
            if(statosCharacter.armado){
                characterMecanic.PullTrigger(inputs.disparar,wallFront,statosCharacter.speed);
            }

        #endregion
       
    }    

    private void LateUpdate() {

        if(!statosCharacter.pilotandoVeiculo){
            #region CharacterAnimation

                characterAnimation.AimTarget(hud.hudComponentesCharacter,true);
                characterAnimation.AnimatonMove(inputs.xInput,inputs.zInput);
                characterAnimation.AgaicharLevanta(inputs.agaicharInput);
                characterAnimation.RigBuilderControler();

            #endregion
        }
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
            statosCharacter.armado = inputs.armado;

            if(inputs.correrInput) inputs.agaicharInput = false;

            if(inputs.agaicharInput && inputs.jumpInput){
                inputs.agaicharInput = false;
                inputs.jumpInput = false;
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
   public bool disparar;
   public bool reload;
}
