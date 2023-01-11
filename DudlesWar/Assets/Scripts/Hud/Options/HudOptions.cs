using System.Net.Mime;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HudOptions : MonoBehaviour
{
    [SerializeField] GameObject abasConfiguration;
    SetingsManager setingsManager = new SetingsManager();

    private void Start() {
        
        foreach (Transform item in abasConfiguration.transform)
        {
            foreach (Transform modulo in item.GetChild(0).GetChild(0))
            {
                if(modulo.GetComponent<Image>() != null){
                    modulo.gameObject.AddComponent<Modulo>();                    
                    modulo.gameObject.GetComponent<Modulo>().setingsManager = this.setingsManager;
                    modulo.gameObject.GetComponent<Modulo>().abaPai = item.gameObject;
                }
            }

        }

    }    
   
}
