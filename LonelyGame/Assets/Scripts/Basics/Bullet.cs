using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public LayerParticles[] impactParticles;
    [HideInInspector] public Transform gumOringem;

    // Start is called before the first frame update
    void OnCollisionEnter(Collision other)
    {
        AplicaDano(other);
        InstatiateParticle(other);
    }

    void AplicaDano(Collision collision){

        if (!collision.collider.isTrigger)
        {
            if(collision.collider.gameObject.GetComponentInParent<AviaoControl>() != null){
                if(collision.collider.gameObject.GetComponentInParent<AviaoControl>().statos.shild > 0){
                    collision.collider.gameObject.GetComponentInParent<AviaoControl>().statos.shild -= 5;
                    if(collision.collider.gameObject.GetComponentInParent<AviaoControl>().statos.shild < 0)
                    collision.collider.gameObject.GetComponentInParent<AviaoControl>().statos.shild = 0;

                }else if(collision.collider.gameObject.GetComponentInParent<AviaoControl>().statos.hp > 0){

                    collision.collider.gameObject.GetComponentInParent<AviaoControl>().statos.hp -= 10;

                    if(collision.collider.gameObject.GetComponentInParent<AviaoControl>().statos.hp < 0)
                    collision.collider.gameObject.GetComponentInParent<AviaoControl>().statos.hp = 0;

                }               

            }
        }
    }

    void InstatiateParticle(Collision collision)
    {
        if (!collision.collider.isTrigger)
        {
            PropertyObject.MaterialFisic propertObj = PropertyObject.MaterialFisic.Nulo;
            if (collision.collider.gameObject.GetComponent<PropertyObject>() != null)
                propertObj = collision.collider.gameObject.GetComponent<PropertyObject>().materialFisic;
            else if (collision.collider.transform.root.GetComponent<PropertyObject>())
                propertObj = collision.collider.transform.root.GetComponent<PropertyObject>().materialFisic;

            for (int i = 0; i < impactParticles.Length; i++)
            {
                if (propertObj == impactParticles[i].propertObject)
                {
                    GameObject particleObj = Instantiate(impactParticles[i].particula);
                    particleObj.transform.position = collision.contacts[0].point;
                    particleObj.transform.rotation = transform.rotation;
                }
            }

            BulletOrigen();

        }
    }

    public void BulletOrigen()
    {
        this.gameObject.GetComponent<TrailRenderer>().enabled = false;
        this.gameObject.SetActive(false);       
        transform.SetParent(gumOringem);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.Euler(0,0,0);
        this.gameObject.GetComponent<Rigidbody>().velocity = Vector3.zero;
    }

    [System.Serializable]
    public class LayerParticles
    { 
        public PropertyObject.MaterialFisic propertObject = new PropertyObject.MaterialFisic();
        public GameObject particula;
    }

}
