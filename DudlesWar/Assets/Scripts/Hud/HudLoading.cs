using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class HudLoading : MonoBehaviour
{

    [SerializeField] TMP_Text percentTxt;
    [SerializeField] Image progressBar;
    float percent = 0;


    public void Start(){
        
        String sceneName = PlayerPrefs.GetString("SCENE_TO_LOAD","Menu");
        PlayerPrefs.SetString("SCENE_TO_LOAD", "Menu");
        PlayerPrefs.Save();
        progressBar.fillAmount = 0;
        percentTxt.text = "0 %";
        StartCoroutine(LoadSceneAsync(sceneName));

    }

    public static void LoadScene(string sceneName){

        PlayerPrefs.SetString("SCENE_TO_LOAD", sceneName);
        PlayerPrefs.Save();
        SceneManager.LoadScene("LoadScene");

    }

    IEnumerator LoadSceneAsync(string sceneName){

        yield return new WaitForSeconds(1);
        System.GC.Collect();

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        
        asyncLoad.allowSceneActivation = false;

        while (!asyncLoad.isDone)
        {
            
            progressBar.fillAmount = (Mathf.MoveTowards(progressBar.fillAmount + 0.1f, asyncLoad.progress, Time.deltaTime));

            percent = (Mathf.MoveTowards(progressBar.fillAmount, asyncLoad.progress, Time.deltaTime) * 100);

            percentTxt.text = (percent >= 98)? "100 %" : (int)(percent) +" %";

            if(asyncLoad.progress >= 0.9f){
                asyncLoad.allowSceneActivation = true;
            }

            yield return new WaitForEndOfFrame();
        }     

    }
}
