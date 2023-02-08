using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class CharacterAnimation
{
    Animator animator;
    BasicStatos statos;
    Transform aimTarget;
    RigBuilder rigBuilder;
    Rig rigBadyAim, rigWeaponPose, rigWeaponAiming, rigHendIK;

    public CharacterAnimation(BasicStatos statos, Animator animator,Transform aimTarget,RigBuilder rigBuilder){
        this.statos = statos;
        this.animator = animator;
        this.aimTarget = aimTarget;
        this.rigBuilder = rigBuilder;
        this.rigBadyAim = this.rigBuilder.layers[0].rig;
        this.rigWeaponPose = this.rigBuilder.layers[1].rig;
        this.rigWeaponAiming = this.rigBuilder.layers[2].rig;
        this.rigHendIK = this.rigBuilder.layers[3].rig; 
    }

    public void RigBuilderControler(){
        RigBuilderDesactiveAll();
    }

    void RigBuilderDesactiveAll(){
        for (int i = 0; i < rigBuilder.layers.Count; i++)
        {
            rigBuilder.layers[i].rig.weight = Mathf.Lerp(rigBuilder.layers[i].rig.weight,(!statos.armado)? 0 : 1,0.12f); 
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

    public void AnimatonMove(float x, float z){

        float smoothDamp = 0.12f;
        float clempedX = Mathf.Clamp(x,-1f , 1f);
        float clempedZ = Mathf.Clamp(z,-1f , 1f);
        float clempedSpeed = Mathf.Clamp(statos.speed/10, 0f , 10f);

        //Debug.Log("clempedX : " + clempedX); 
        //Debug.Log("clempedZ : " + clempedZ);
        //Debug.Log("clempedSpeed : " + clempedSpeed);

        
        animator.SetBool("Armado",statos.armado);

        if(statos.armado){
            animator.SetFloat("X",clempedX,smoothDamp,Time.deltaTime);
            animator.SetFloat("Z",clempedZ,smoothDamp,Time.deltaTime);
        }

        animator.SetFloat("Speed",clempedSpeed, smoothDamp,Time.deltaTime);
    }

    public void TurnAround(float clempedTurn){
       
       animator.SetFloat("Turn",clempedTurn,0.12f,Time.deltaTime);
       
    }

    public void AgaicharLevanta(bool agaichado){
        
        animator.SetFloat("Agaichado",agaichado? 1 : 0,0.12f,Time.deltaTime);
        
    }

    public void AimTarget(HudComponentesCharacter hudComponentesCharacter,bool lerpActive){

        if(lerpActive)
            aimTarget.position = Vector3.Lerp(aimTarget.position,hudComponentesCharacter.MouseAimPos, 0.12f);
        else
            aimTarget.position = hudComponentesCharacter.MouseAimPos;
    
    }
    
}