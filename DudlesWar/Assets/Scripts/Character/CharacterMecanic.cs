using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMecanic
{
    BasicStatos statos;
    GameObject character;
    GameObject hendWelpon;

    public CharacterMecanic(GameObject character, BasicStatos statos,GameObject hendWelpon){

        this.character = character;
        this.statos = statos;
        this.hendWelpon = hendWelpon;

    }

    public void PullTrigger(bool disparar, bool checkWall,float speedBody){
        
        GameObject arma = hendWelpon.transform.GetChild(0).GetChild(0).gameObject;
        
        if(arma.activeSelf){
            if(arma.GetComponent<Energetica>() != null){
                Energetica armaSetada = arma.GetComponent<Energetica>();
            }else
            if(arma.GetComponent<Branca>() != null){
                Branca armaSetada = arma.GetComponent<Branca>();
            }else
            if(arma.GetComponent<Pistola>() != null){
                Pistola armaSetada = arma.GetComponent<Pistola>();
                armaSetada.Disparar(disparar,checkWall,speedBody);
            }else
            if(arma.GetComponent<SMG>() != null){
                SMG armaSetada = arma.GetComponent<SMG>();
            }else
            if(arma.GetComponent<AR>() != null){
                AR armaSetada = arma.GetComponent<AR>();
            }else
            if(arma.GetComponent<Carabina>() != null){
                Carabina armaSetada = arma.GetComponent<Carabina>();
            }else
            if(arma.GetComponent<Explosiva>() != null){
                Explosiva armaSetada = arma.GetComponent<Explosiva>();
            }
            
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
        
        hendWelpon.transform.GetChild(0).gameObject.SetActive(false);
        statos.character.GetComponent<SphereCollider>().enabled = false;
        statos.character.GetComponent<Rigidbody>().isKinematic = true;
        statos.character.GetComponentInChildren<CapsuleCollider>().enabled = false;
        statos.character.transform.SetParent(banco);
        statos.character.transform.localPosition = Vector3.zero;
        statos.character.transform.localRotation = Quaternion.Euler(Vector3.zero);
        
    }

}
