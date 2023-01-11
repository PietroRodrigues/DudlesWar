using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HudMenu : MonoBehaviour
{
    [SerializeField] GameObject abasPrincipais;
    [SerializeField] GameObject abasPerfil;
    [SerializeField] GameObject abasConfiguration;

    //Componentes de tansição de Cena
    [SerializeField] GameObject LoaderUI;
    [SerializeField] Image progressBar;

    AbasTransation abasTransations;

    private void Awake() {
        abasTransations = new AbasTransation(abasPrincipais,abasPerfil,abasConfiguration);
    }

    public void AbaTransation(GameObject aba){
        
        abasTransations.ChamaAba(aba);
    }

    public void LoadOtherScene(string sceneName){
        HudLoading.LoadScene(sceneName);
    }

}