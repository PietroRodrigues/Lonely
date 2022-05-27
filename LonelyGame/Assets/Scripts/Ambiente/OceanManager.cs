using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OceanManager : MonoBehaviour
{
    public float wavesHeigth = 500f;
    public float wavesFrequency = 1f;
    public float wavesSpeed = 4f;
    
    public Transform ocean;

    Material oceanMat;

    Texture2D wavesDisplacement;

    // Start is called before the first frame update
    void Start()
    {
        SetVariables();

    }

    void SetVariables(){

        oceanMat  = ocean.GetComponent<Renderer>().sharedMaterial;
        wavesDisplacement = (Texture2D)oceanMat.GetTexture("_WavesDisplacement");

    }

    public float waterHeightAtPosition(Vector3 position){

        return ocean.position.y + wavesDisplacement.GetPixelBilinear(position.x * wavesFrequency/100, position.z * wavesFrequency/100 + Time.time * wavesSpeed/100).g * wavesHeigth/100 * ocean.localScale.x;

    }

    private void OnValidate() {
        
        if(!oceanMat){
            SetVariables();
        }

        UpdateMaterial();

    }

    void UpdateMaterial(){

        oceanMat.SetFloat("_WavesFrequency",wavesFrequency/100);
        oceanMat.SetFloat("_wavesSpeed",wavesSpeed/100);
        oceanMat.SetFloat("_WavesHeight",wavesHeigth/100);

    }

}
