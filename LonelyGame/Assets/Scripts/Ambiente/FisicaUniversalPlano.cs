using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FisicaUniversalPlano : MonoBehaviour
{
    [SerializeField]
    public float planetMass;

    readonly float G = 100f;
    
    float Fg = 0;

    GameObject[] rbs;

    // Start is called before the first frame update
    void Start()
    {
        rbs = GameObject.FindGameObjectsWithTag("rbs");
    }

    private void FixedUpdate() {
        Gravity();
    }

    // Update is called once per frame
    void Gravity()
    {
        foreach (GameObject corpo in rbs)
        {
            if(!corpo.Equals(this.gameObject)){

               float m1 =corpo.GetComponent<Rigidbody>().mass;
               float m2 = planetMass;
               float r = Vector3.Distance(corpo.transform.position, new Vector3(corpo.transform.position.x,-500,corpo.transform.position.z));

               Fg = GravidadeUniversal(m1, m2, r);
               
               corpo.GetComponent<Rigidbody>().AddForce(-(Vector3.up).normalized * Fg);
               
            }
        }
    }

    public float GravidadeUniversal(float m1 , float m2, float r){

        var fg = G * (m1 * m2) / (r * r);

        return fg;

    }
}
