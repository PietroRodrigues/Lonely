using System.Diagnostics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClaudScript : MonoBehaviour
{

    public float minSize;
    public float maxSize;
    public float yMult;
    
    // Start is called before the first frame update
    void Start()
    {
        float sizeRandom = Random.Range(minSize,maxSize);
        Vector3 randSize = new Vector3(sizeRandom, sizeRandom + yMult,sizeRandom);
        transform.localScale = randSize;
    } 
   
}
