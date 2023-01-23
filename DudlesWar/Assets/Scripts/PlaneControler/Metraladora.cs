using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Metraladora
{
    private Transform[] metralhadoras;
    GameObject[,] BoxBullet;
    Transform[] particles;
    Tempo tempo = new Tempo();
    int bulletsInBox = 0;
    GameObject bullet;
    float speedBody = 0;

    bool primeiroTiro;

    public Metraladora(Transform[] metralhadoras, GameObject bullet, int bulletsInBox)
    {
        this.metralhadoras = metralhadoras;
        this.bulletsInBox = bulletsInBox;
        this.bullet = bullet;

        particles = new Transform[this.metralhadoras.Length];

        BoxBullet = new GameObject[this.metralhadoras.Length, bulletsInBox];

        for (int i = 0; i < this.metralhadoras.Length; i++)
        {
            particles[i] = this.metralhadoras[i].Find("Particle").transform;
            Transform cxBalas = this.metralhadoras[i].Find("BoxBullets");          

            for (int y = 0; y < this.bulletsInBox; y++)
            {
                GameObject bala = GameObject.Instantiate(bullet);
                bala.name = (y+1).ToString();
                bala.GetComponent<Bullet>().gumOringem = cxBalas;
                bala.GetComponent<Bullet>().BulletOrigen();
                BoxBullet[i, y] = bala;               
            }
        }
    }

    public void SpeedBody(float speed)
    {
        speedBody = speed;
    }

    public void Ponto50(bool atack , bool underWater)
    {  
        if (!underWater){   
             
            if(atack){       
                if (tempo.CronometroPorMileseg(100) || primeiroTiro){
                    AnimationStart();
                    FireBullet();
                    primeiroTiro = false;
                }                
            }else{
                AnimationStop();
                tempo.Reset();
                primeiroTiro = true;
            }
                    
        }
        
    }

    void FireBullet()
    {           
        for (int i = 0; i < metralhadoras.Length; i++)
        {
            if(metralhadoras[i].GetChild(0).childCount != 0){                
                GameObject bullet = metralhadoras[i].GetChild(0).transform.GetChild(0).gameObject;
                
                if (!bullet.activeSelf)
                {                  
                    bullet.GetComponent<Bullet>().Disparar(speedBody);
                }
            }
        }      
    }

    public void bulletReturn(Vector3 posAviao, float maxDistanceReset)
    {
        for (int i = 0; i < BoxBullet.GetLength(0); i++)
        {
            for (int y = 0; y < BoxBullet.GetLength(1); y++)
            {
                GameObject bullet = BoxBullet[i, y];
                if (bullet.activeSelf)
                {
                    if (Vector3.Distance(bullet.transform.position, posAviao) >= maxDistanceReset)
                    {   
                        bullet.GetComponent<Bullet>().BulletOrigen();
                        y = bulletsInBox;
                    }
                }
            }
        }
    }
    
    void AnimationStart()
    {
        for (int i = 0; i < particles.Length; i++)
        {
            foreach (Transform particleSysten in particles[i].transform)
            {
                ParticleSystem p = particleSysten.GetComponent<ParticleSystem>();
                
                if(p.isStopped){
                    
                    var main = p.main;
                    main.loop = true;
                    p.Play();
                   
                }
            }                
            
        }
      
    }

    void AnimationStop()
    {
        for (int i = 0; i < particles.Length; i++)
        {
            foreach (Transform particleSysten in particles[i].transform)
            {
                ParticleSystem p = particleSysten.GetComponent<ParticleSystem>();
                var main = p.main;
                main.loop = false;
                p.Stop();
                               
            } 
            
        }
      
    }

}