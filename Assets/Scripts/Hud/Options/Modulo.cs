using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Modulo : MonoBehaviour
{   
    public SetingsManager setingsManager;
    public GameObject abaPai;
    public string nome = "";    
    public string valorString = "";
    public int valorInt = 0;

    private void Start() {
            
        nome = this.transform.Find("NomeModulo").GetComponent<TMP_Text>().text;
        gameObject.name = nome;

        if(transform.Find("esq") != null){
            transform.Find("esq").GetComponent<Button>().onClick.AddListener(() => {
                StartFuntions();
            });
        }
        if(transform.Find("dir") != null){
            transform.Find("dir").GetComponent<Button>().onClick.AddListener(() => {
                StartFuntions();
            });
        }
        if(transform.Find("Fundo") != null){
            transform.Find("Fundo").Find("Prenchi").gameObject.AddComponent<Button>().onClick.AddListener(() => {
                StartFuntions();
            });
        }
        if(transform.Find("btnRedefinir") != null){
            transform.Find("btnRedefinir").GetComponent<Button>().onClick.AddListener(() => {
                StartFuntions();
            });
        }
        if(transform.Find("atalho") != null){
            Transform atalho = transform.Find("atalho");
            atalho.Find("primario").gameObject.AddComponent<Button>().onClick.AddListener(() => {
                StartFuntions();
            });
            atalho.Find("secundario").gameObject.AddComponent<Button>().onClick.AddListener(() => {
                StartFuntions();
            });
            atalho.Find("limpar").gameObject.AddComponent<Button>().onClick.AddListener(() => {
                StartFuntions();
            });
        }
    }

    void StartFuntions(bool v_f = false, int valor = 0,string valorString = ""){
        if(abaPai.name == "VideoScrol"){
            setingsManager.videoSetings.Interagir(nome,v_f,valor,valorString);
        }
        else if(abaPai.name == "JogoScrol"){
            setingsManager.jogoSetings.Interagir(nome,v_f,valor,valorString);
            }
        else if(abaPai.name == "InterfaceDoJogoScrol"){
            setingsManager.interfaceSetings.Interagir(nome,v_f,valor,valorString);
            }
        else if(abaPai.name == "AudioScrol"){
            setingsManager.audioSetings.Interagir(nome,v_f,valor,valorString);
            }
        else if(abaPai.name == "MouseScrol"){
            setingsManager.mouseSetings.Interagir(nome,v_f,valor,valorString);
            }
        else if(abaPai.name == "TecladoScrol"){
            setingsManager.tecladoSetings.Interagir(nome,v_f,valor,valorString);
            }
        else if(abaPai.name == "CotroleScrol"){
            setingsManager.controleSetings.Interagir(nome,v_f,valor,valorString);
            }
    }

}
