using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMecanic
{
    BasicStatos statos;
    GameObject character;
    GameObject SelectedWelpon = null;
    Inventario inventario;

    public CharacterMecanic(GameObject character, BasicStatos statos,GameObject SelectedWelpon,Inventario inventario){

        this.character = character;
        this.statos = statos;
        this.SelectedWelpon = SelectedWelpon;
        this.inventario = inventario;

    }

    public void PullTrigger(bool disparar, bool checkWall,float speedBody){        
        
        GameObject arma = null;

        if(SelectedWelpon.transform.GetChild(0).GetChild(0).gameObject != null){
            arma = SelectedWelpon.transform.GetChild(0).GetChild(0).gameObject;
        }

        if(arma != null){
            if(arma.GetComponent<Energetica>() != null){
                Energetica armaSetada = arma.GetComponent<Energetica>();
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
                armaSetada.Disparar(disparar,checkWall,speedBody);
            }else
            if(arma.GetComponent<Carabina>() != null){
                Carabina armaSetada = arma.GetComponent<Carabina>();
            }else
            if(arma.GetComponent<Explosiva>() != null){
                Explosiva armaSetada = arma.GetComponent<Explosiva>();
            }
            
        }
    }

    public bool PegarDrop(bool interation){

        (bool see , GameObject drop) = RayDrop();
     
        if (interation)
        {
            if(see){  
                DropVerific(drop);         
            }
        }

        return see;

    }

    (bool, GameObject) RayDrop(){

        bool see = false;
        GameObject drop = null;
        
        RaycastHit hit;
                
        Ray ray = new Ray(Camera.main.gameObject.transform.position,Camera.main.gameObject.transform.forward);

        if (Physics.Raycast(ray.origin, ray.direction, out hit, 12))
        {
            if (hit.collider.isTrigger && hit.collider.gameObject.tag == "Drops")
            {
                see = true;
                drop = hit.collider.gameObject;
            }
        }

        return (see , drop);
    }

    public void FliparItem(bool armado){
        inventario.Chooseitem(armado);
    } 

    void DropVerific(GameObject drop){
        
        if(drop.GetComponent<Energetica>() != null){

        }

        if(drop.GetComponent<Pistola>() != null || drop.GetComponent<SMG>() != null){
            SetaDropLocation(drop,inventario.bag.ArmaPequena.Arma);                    
        }

        if(drop.GetComponent<AR>() != null || drop.GetComponent<Carabina>() != null){
            SetaDropLocation(drop,inventario.bag.ArmaLonga.Arma);
        }   

        Debug.Log("peguei Figurativamente o drop, Presisa fazer a logica aki Onome do drop é: " + drop.name);

    }

    void SetaDropLocation(GameObject drop,GameObject begPai){
        drop.transform.SetParent(begPai.transform);
        drop.transform.localPosition = Vector3.zero;
        drop.transform.localEulerAngles = Vector3.zero;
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
