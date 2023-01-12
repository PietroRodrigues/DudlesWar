using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMecanic
{
    BasicStatos statos;
    GameObject character;

    public CharacterMecanic(GameObject character, BasicStatos statos){

        this.character = character;
        this.statos = statos;

    }

    public void DrawKeepWeapon(bool armado){

    }

    public void Fire(bool fire,bool CheckWall){
        
        if(fire && !CheckWall){
            
        }else{
        
        }

    }

    public void EntrarVeiculo(bool interagirInput, GameObject meuVeiculo){

        if(interagirInput){
            if(meuVeiculo != null){
                if(Vector3.Distance(character.transform.position ,meuVeiculo.transform.position) < 5){           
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
