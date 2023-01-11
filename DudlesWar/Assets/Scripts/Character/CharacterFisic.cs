using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterFisic
{
    BasicStatos statos;
    Rigidbody rb;
    CapsuleCollider capsule;
    float jumpForce;
    Vector3 moveAmount;
    Vector3 smootMoveSpeed;

    float x = 0;
    float z = 0;

    public CharacterFisic(Rigidbody rb,CapsuleCollider capsule, BasicStatos statos,float jumpForce){

        this.rb = rb;
        this.capsule = capsule;
        this.statos = statos;
        this.jumpForce = jumpForce;

    }

    public void MoveSetVars(float xInput, float zInput,float speed,bool foco,bool agaichado, bool correndoFast){   

        moveAmount = Vector3.zero;
        this.x = xInput;
        this.z = zInput;
        float speedSet = 0;

        if(this.x == 0 &&  this.z == 0){
            speedSet = 0;
        }else{
            if(!agaichado && !correndoFast){
                speedSet = 6.666666f;
            }else if(agaichado && !correndoFast){
                speedSet = 3.333333f;
            }else if((correndoFast && !agaichado && !foco)){
                speedSet = 10;
            }
        }            

        statos.speed = Mathf.MoveTowards(statos.speed, speedSet, Time.deltaTime * 30);

        if(statos.armado){

            if(this.z == 1){
                moveAmount = Vector3.SmoothDamp(moveAmount, rb.transform.forward, ref smootMoveSpeed, 0.15f);
            
            }else if(this.z == -1){
                moveAmount = Vector3.SmoothDamp(moveAmount, -rb.transform.forward, ref smootMoveSpeed, 0.15f);                    
            }        
            if(this.x == 1){
                moveAmount = Vector3.SmoothDamp(moveAmount, rb.transform.right , ref smootMoveSpeed, 0.15f);
            
            }else if(this.x == -1){
                moveAmount = Vector3.SmoothDamp(moveAmount, -rb.transform.right, ref smootMoveSpeed, 0.15f);                
            }

        }else{
            
            moveAmount = Vector3.SmoothDamp(moveAmount, rb.transform.forward, ref smootMoveSpeed, 0.15f);

        }

    }    

    public void Movimentation(){
        if(!statos.pilotandoVeiculo){               

            rb.MovePosition((rb.position + moveAmount.normalized * (statos.speed) * Time.fixedDeltaTime));

            float camY =  Camera.main.transform.eulerAngles.y;
            
            if(statos.armado){

                rb.transform.rotation = Quaternion.Slerp(rb.transform.rotation, Quaternion.Euler(0, camY + rb.transform.rotation.y, 0), Time.deltaTime * 10);

            }else{
            
                if(this.x == 1){                        
                    rb.transform.rotation = Quaternion.Slerp(rb.transform.rotation, Quaternion.Euler(0,camY + 90f,0), Time.deltaTime * 10);
                }
                if(this.x == -1){
                    rb.transform.rotation = Quaternion.Slerp(rb.transform.rotation, Quaternion.Euler(0,camY - 90f,0), Time.deltaTime * 10);                     
                }        
                if(this.z == 1){
                    rb.transform.rotation = Quaternion.Slerp(rb.transform.rotation, Quaternion.Euler(0,camY,0), Time.deltaTime * 10);

                }
                if(this.z == -1){
                    rb.transform.rotation = Quaternion.Slerp(rb.transform.rotation, Quaternion.Euler(0,camY - 180f,0), Time.deltaTime * 10);                                
                }
            }                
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

    public void Fire(bool fire,bool CheckWall){
        
        if(fire && !CheckWall){
            
        }else{
        
        }

    }

    public bool CheckWall(Vector3 checkWall,float checkWallSize){

       Collider[] hitColiders = Physics.OverlapSphere(checkWall,checkWallSize);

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

    public void EntrarVeiculo(bool interagirInput, GameObject meuVeiculo){

        if(interagirInput){
            if(meuVeiculo != null){
                if(Vector3.Distance(rb.transform.position ,meuVeiculo.transform.position) < 5){           
                    foreach (Transform acento in meuVeiculo.GetComponent<StatosVeiculo>().acentos)
                    {
                        if (acento.childCount == 0)
                        {                      
                            statos.pilotandoVeiculo = true;
                            statos.veiculo = meuVeiculo.gameObject;
                            statos.veiculo.layer = LayerMask.NameToLayer("Ignore Raycast");                
                            DesativaTudo(acento);                       
                        }
                    }
                }
            }
        }        
        
    }

    void DesativaTudo(Transform banco){
      
        statos.character.GetComponent<SphereCollider>().enabled = false;
        statos.character.GetComponent<Rigidbody>().isKinematic = true;
        statos.character.GetComponentInChildren<CapsuleCollider>().enabled = false;
        statos.character.transform.SetParent(banco);
        statos.character.transform.localPosition = Vector3.zero;
        statos.character.transform.localRotation = Quaternion.Euler(Vector3.zero);
        
    }


}
