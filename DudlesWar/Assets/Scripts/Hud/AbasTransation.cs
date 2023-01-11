using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AbasTransation
{
    GameObject abasPrincipais;
    GameObject abasPerfil;
    GameObject abasConfiguration;

    Dictionary<string, GameObject> DIC_abasPrincipais = new Dictionary<string, GameObject>();
    Dictionary<string, GameObject> DIC_abasPerfil = new Dictionary<string, GameObject>();
    Dictionary<string, GameObject> DIC_abasConfiguration = new Dictionary<string, GameObject>();

    public AbasTransation(GameObject abasPrincipais,GameObject abasPerfil,GameObject abasConfiguration){

        this.abasPrincipais = abasPrincipais;
        this.abasPerfil = abasPerfil;
        this.abasConfiguration = abasConfiguration;

        foreach (Transform item in abasPrincipais.transform)
        {
            DIC_abasPrincipais.Add(item.name,item.gameObject);
        }
        foreach (Transform item in abasPerfil.transform)
        {
            DIC_abasPerfil.Add(item.name,item.gameObject);
        }
        foreach (Transform item in abasConfiguration.transform)
        {
            DIC_abasConfiguration.Add(item.name,item.gameObject);
        }

    }

    public void ChamaAba(GameObject aba){
        
        if(DIC_abasPrincipais.ContainsKey(aba.name)){
            AbaPrincipal(aba);
        }else if(DIC_abasPerfil.ContainsKey(aba.name)){
            AbaPerfil(aba);
        }else if(DIC_abasConfiguration.ContainsKey(aba.name)){
            AbaConfiguration(aba);
        }
    }

    void AbaPrincipal(GameObject aba){
        
        foreach (Transform item in abasPrincipais.transform)
        {   
            if(item.name == aba.name)
                item.gameObject.SetActive(true);      
            else{
                item.gameObject.SetActive(false);
                 if(aba.name == "Perfil")
                    if(item.name == "Play")
                        item.gameObject.SetActive(true);   
            }
            
        }
    }

    void AbaPerfil(GameObject aba){
        
        foreach (Transform item in abasPerfil.transform)
        {
            if(item.name == aba.name)
                item.gameObject.SetActive(true);
            else{
                if(aba.name != "Sair do Jogo")
                item.gameObject.SetActive(false);
            }
        }
    }

    void AbaConfiguration(GameObject aba){
        
        foreach (Transform item in abasConfiguration.transform)
        {
            if(item.name == aba.name)
                item.gameObject.SetActive(true);
            else
                item.gameObject.SetActive(false);
        }
    }

}
