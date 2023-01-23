using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public LayerParticles[] impactParticles;
    public Transform gumOringem;
    StatosVeiculo statosVeiculo;
    [SerializeField] float speed;
    [HideInInspector] public float speedBody = 0;
    Rigidbody rb;
    TrailRenderer trailRenderer;

    void Awake(){
        rb =  GetComponent<Rigidbody>();
        trailRenderer = GetComponent<TrailRenderer>();
    }

    // Start is called before the first frame update
    void OnCollisionEnter(Collision other)
    {
        statosVeiculo = other.collider.gameObject.GetComponentInParent<StatosVeiculo>();
        AplicaDano(other,statosVeiculo);
        InstatiateParticle(other);
    }

    void AplicaDano(Collision other, StatosVeiculo statosVeiculo){

        if (!other.collider.isTrigger)
        {
            if(statosVeiculo != null){
                if(statosVeiculo.Energia > 0){
                    statosVeiculo.Energia -= 5;
                    if(statosVeiculo.Energia < 0)
                    statosVeiculo.Energia = 0;

                }else if(statosVeiculo.hp > 0){

                    statosVeiculo.hp -= 10;

                    if(statosVeiculo.hp < 0)
                    statosVeiculo.hp = 0;

                }               

            }
        }
    }

    void InstatiateParticle(Collision other)
    {
        if (!other.collider.isTrigger)
        {
            PropertyObject.MaterialFisic propertObj = PropertyObject.MaterialFisic.Nulo;
            
            if (other.collider.gameObject.GetComponent<PropertyObject>() != null)
                propertObj = other.collider.gameObject.GetComponent<PropertyObject>().materialFisic;
            else if (other.collider.transform.root.GetComponent<PropertyObject>())
                propertObj = other.collider.transform.root.GetComponent<PropertyObject>().materialFisic;

            for (int i = 0; i < impactParticles.Length; i++)
            {
                if (propertObj == impactParticles[i].propertObject)
                {
                    GameObject particleObj = Instantiate(impactParticles[i].particula);
                    particleObj.transform.position = other.contacts[0].point;
                    particleObj.transform.rotation = transform.rotation;
                }
            }

            BulletOrigen();

        }
    }

    public void BulletOrigen()
    {   
        this.gameObject.SetActive(false);
        this.transform.SetParent(gumOringem);    
        transform.localPosition = new Vector3(0,0,0);
        transform.localRotation = Quaternion.Euler(0,0,0);
        trailRenderer.Clear();
        
        if(rb != null)
            rb.velocity = Vector3.zero;
    }

    void OnEnable() {
        rb.velocity = this.transform.forward * (speedBody + speed);
        transform.SetParent(null);
    }

    public void Disparar(float speedBody){
        this.speedBody = speedBody;
        this.gameObject.SetActive(true);        
    }

    [System.Serializable]
    public class LayerParticles
    { 
        public PropertyObject.MaterialFisic propertObject = new PropertyObject.MaterialFisic();
        public GameObject particula;
    }

}