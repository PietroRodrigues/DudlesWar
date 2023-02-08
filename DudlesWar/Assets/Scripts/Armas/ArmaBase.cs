using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmaBase : MonoBehaviour
{   
    [SerializeField] string nome;
    [SerializeField] GameObject bullet;
    [SerializeField] int bulletsInCx;    
    [SerializeField] float pressisao;
    [SerializeField] public float cadencia;
    [SerializeField] public float maxDistance;
    [SerializeField] float tempoDeRecarga;
    [SerializeField] float danoBase;
    [SerializeField] public Transform maoGatilho;
    [SerializeField] public Transform maoApoio;

    ParticleSystem particle;
    Transform cxBalas;
    GameObject[] balasInstantiates;
    
    public Sprite reticula;
    
    private void Awake() {
        balasInstantiates = new GameObject[bulletsInCx];
    }
    
    private void Start() {

        particle = transform.Find("Particle").GetComponent<ParticleSystem>();
        cxBalas =  transform.Find("CxBalas");

        BulletsInstantiate();
    }

    private void Update() {

        BulletReturn(transform.position);
    }

    public void AnimationParticleStart()
    {      
        if(particle != null){ 
            if (particle.isStopped)
            {
                particle.Play();
            }            
        }
    }

    public void AnimationParticleStop()
    {      
        if(particle != null){ 
            if (particle.isPlaying)
            {
                particle.Stop();
            }            
        }
    }

    void BulletsInstantiate(){
        
        for (int i = 0; i < this.bulletsInCx; i++)
        {
            GameObject bala = GameObject.Instantiate(bullet);
            bala.name = "Bala_" + nome + "_" + (i+1).ToString();
            bala.GetComponent<Bullet>().gumOringem = cxBalas;
            bala.GetComponent<Bullet>().BulletOrigen();
            balasInstantiates[i] = bala;               
        }
        

    }

    public void BulletReturn(Vector3 posOrigen)
    {
        for (int i = 0; i < balasInstantiates.Length; i++)
        {
            GameObject bullet = balasInstantiates[i];
            if (bullet.activeSelf)
            {
                if (Vector3.Distance(bullet.transform.position, posOrigen) >= maxDistance)
                {   
                    bullet.GetComponent<Bullet>().BulletOrigen();
                    i = balasInstantiates.Length;
                }
            }
        }        
    }

    public void Fire(float speed){       
            
        if(cxBalas.childCount != 0){                
            GameObject bullet = cxBalas.transform.GetChild(0).gameObject;
            
            if (!bullet.activeSelf)
            {                  
                bullet.GetComponent<Bullet>().Disparar(speed);
            }
        }       

    }   

    void Recuo(){

    }
}
