using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterFisic
{
    CharacterAnimation characterAnimation;
    BasicStatos statos;
    Rigidbody rb;
    CapsuleCollider capsule;
    float jumpForce;
    Vector3 moveAmount;
    Vector3 smootMoveSpeed;
    Transform cam;
    Transform aimTarget;
    bool rotacionar;

    float x = 0;
    float z = 0;

    public CharacterFisic(Rigidbody rb,CapsuleCollider capsule, BasicStatos statos,Transform aimTarget,CharacterAnimation characterAnimation,float jumpForce){

        this.rb = rb;
        this.aimTarget = aimTarget;
        this.cam = Camera.main.transform;
        this.capsule = capsule;
        this.statos = statos;
        this.jumpForce = jumpForce;
        this.characterAnimation = characterAnimation;

    }

    public void MoverCharacterAWSD(float xInput, float zInput,float speed,bool foco,bool agaichado, bool correndoFast){ 
        
        moveAmount = Vector3.zero;
        this.x = xInput;
        this.z = zInput;
        float speedSet = 0;

        if(this.x == 0 &&  this.z == 0){
            speedSet = 0;
        }else{
            if(!agaichado && !correndoFast){
                speedSet = 7;
            }else if(agaichado && !correndoFast){
                speedSet = 4;
            }else if((correndoFast && !agaichado && !foco)){
                speedSet = 10;
            }
        }            

        statos.speed = Mathf.Lerp(statos.speed, speedSet, 0.12f);

        moveAmount = Vector3.SmoothDamp(moveAmount, (rb.transform.forward * z + rb.transform.right * x), ref smootMoveSpeed, 0.15f);

        Movimentation();

    }    

    void Movimentation(){
        if(!statos.pilotandoVeiculo){               

            float camY =  Camera.main.transform.eulerAngles.y;
            float currentRotation = rb.transform.rotation.eulerAngles.y;

            if(x != 0 || z != 0){
                    rb.transform.rotation = Quaternion.Slerp(rb.transform.rotation, Quaternion.Euler(0, camY + rb.transform.rotation.y, 0),0.12f);
            }else{

                if(ForwardCheck(rb.transform,aimTarget.position,40) == 0){
                   rotacionar = true;
                }

                if(rotacionar){
                    rb.transform.rotation = Quaternion.Slerp(rb.transform.rotation, Quaternion.Euler(0, camY + rb.transform.rotation.y, 0),0.12f);

                    float desiredRotation = camY + rb.transform.rotation.y;
                    float turnDirection = Mathf.Sign(desiredRotation - currentRotation);
                
                    characterAnimation.TurnAround(turnDirection);    

                    if(Quaternion.Angle(rb.transform.rotation,Quaternion.Euler(0, camY + rb.transform.rotation.y, 0)) < 2){
                        rotacionar = false;                       
                    }
                }else{
                    characterAnimation.TurnAround(0);
                }

            }

            rb.MovePosition((rb.position + moveAmount.normalized * (statos.speed) * Time.fixedDeltaTime));

            if(Quaternion.Angle(rb.transform.rotation,Quaternion.Euler(0, camY + rb.transform.rotation.y, 0)) < 2){
               
            }                
        }
    }

    float ForwardCheck(Transform elementTransform, Vector3 pontVerific, int anguloLimit){

        Vector3 direction = (new Vector3(pontVerific.x,elementTransform.position.y,pontVerific.z) - elementTransform.position).normalized;

        float dot = Vector3.Dot(elementTransform.forward, direction);

        float limit = Mathf.Sin(anguloLimit * Mathf.Deg2Rad);

        if(dot > limit){
            return 1;           
        }else{
            return 0; 
        }

    }

    public void jump(bool junpInput,float jumpForce,Transform GrondCheckPos,float GrondCheckSize){

        Collider[] hitColiders = Physics.OverlapSphere(GrondCheckPos.position,GrondCheckSize);

        int hits = 0;

        for (int i = 0; i < hitColiders.Length; i++)
        {
            if(!hitColiders[i].isTrigger)
                hits++;
        }

        if(hits > 1){
            statos.isGrounded = true;              
        }else{
            statos.isGrounded = false;                            
        }          

        if(junpInput && statos.isGrounded){
            
            rb.AddForce(rb.transform.up * jumpForce, ForceMode.Impulse);         
        }
      
    }

    public bool CheckWall(Transform checkWall,float checkWallSize){

       Collider[] hitColiders = Physics.OverlapSphere(checkWall.position,checkWallSize);

        int hits = 0;

        for (int i = 0; i < hitColiders.Length; i++)
        {
            if(!hitColiders[i].isTrigger)
                hits++;
        }

        if(hits < 2){
            return false;              
        }else{
            return true;                            
        }

    }


}
