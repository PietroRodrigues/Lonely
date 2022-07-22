using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FisicaUniversal : MonoBehaviour
{
    [SerializeField]
    public double planetMass = 6e+21;
    public double planetRaio = 6371;

    readonly float G = 100f;
    
    public double Fg = 0;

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

               double m1 = corpo.GetComponent<Rigidbody>().mass;
               double m2 = planetMass;
               double r = Vector3.Distance(corpo.transform.position, new Vector3(corpo.transform.position.x,-6371,corpo.transform.position.z));

               Fg = GravidadeUniversal(m1, m2, r);
               
               corpo.GetComponent<Rigidbody>().AddForce(-(Vector3.up).normalized * (float)Fg);
               
            }
        }
    }

    public double GravidadeUniversal(double m1 , double m2, double r){

        var fg = G * (m1 * m2) / (r * r);

        return fg;

    }
}
