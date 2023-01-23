using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class CharacterAnimation
{
    Animator animator;

    BasicStatos statos;
    GameObject hendWelpon;
    GameObject aimTarget;
    Transform henzRig;
    Transform[] coudrinsRig;

    RigConstrans rigConstrans;

    public CharacterAnimation(RigConstrans rigConstrans, BasicStatos statos,GameObject hendWelpon,GameObject aimTarget,Transform henzRig, Transform[] coudrinsRig){

        this.statos = statos;
        this.hendWelpon = hendWelpon;
        this.aimTarget = aimTarget;
        this.henzRig = henzRig;
        this.coudrinsRig = coudrinsRig;
        this.rigConstrans = rigConstrans;
        this.animator = rigConstrans.animator;

    }
    
    public void AnimatonMoveArmado(float x, float z){
        
        rigConstrans.rig.weight = 0;

        animator.SetFloat("X",Mathf.Lerp(animator.GetFloat("X"), x,0.12f));
        animator.SetFloat("Z",Mathf.Lerp(animator.GetFloat("Z"), z,0.12f));

    }

    public void AimTarget(HudCharacter hudCharacter){
       aimTarget.transform.position = Vector3.Lerp(aimTarget.transform.position,hudCharacter.MouseAimPos3D(999f),0.12f);
    }
    

    public void DrawWeapon(bool armado){
        if(armado){
            statos.armado = true; 
            hendWelpon.transform.SetParent(henzRig);
            hendWelpon.transform.position = henzRig.position;
            hendWelpon.transform.eulerAngles = henzRig.eulerAngles;
        }       
    }

    public void KeepWeapon(bool armado){
        if(!armado){
            statos.armado = false;
            hendWelpon.transform.SetParent(coudrinsRig[0]);
            hendWelpon.transform.position = coudrinsRig[0].position;
            hendWelpon.transform.eulerAngles = coudrinsRig[0].eulerAngles;
        }
    }
}

[System.Serializable]
public struct RigConstrans
{   
    public Animator animator;

    public Rig rig;
    public MultiAimConstraint aimConstHenzWealpon;
    public MultiAimConstraint aimConstBadySpine;
    public MultiAimConstraint aimConstHead;
    public TwoBoneIKConstraint ikConstHenzWealpon;
    public TwoBoneIKConstraint ikConstHenzApoio;    
}
