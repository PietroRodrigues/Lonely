using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OceanManager : MonoBehaviour
{
    public float wavesHeigth = 500f;
    public float wavesFrequency = 1f;
    public float wavesSpeed = 4f;
    
    public Transform ocean;

    [HideInInspector][SerializeField] Renderer[] oceanRender;
    Material[] oceanMat;

    Texture2D wavesDisplacement;

    // Start is called before the first frame update
    private void Update() {
        
        SetVariables();

    }

    void SetVariables(){

        oceanRender = ocean.GetComponentsInChildren<Renderer>();
        oceanMat = new Material[oceanRender.Length];

        for (int i = 0; i < oceanRender.Length; i++)
        {
            oceanMat[i]  = oceanRender[i].sharedMaterial;
            wavesDisplacement = (Texture2D)oceanMat[i].GetTexture("_WavesDisplacement");
        }
       

    }

    public float waterHeightAtPosition(Vector3 position){

        float waveHeight = 0;

        if(wavesDisplacement != null){
            waveHeight = ocean.position.y + wavesDisplacement.GetPixelBilinear(position.x * wavesFrequency/100, position.z * wavesFrequency/100 + Time.time * wavesSpeed/100).g * wavesHeigth/100 * ocean.localScale.x;
        }
        
        return waveHeight;
    
    }    

    private void OnValidate() {
        
        for (int i = 0; i < oceanRender.Length; i++)
        {         
            if(!oceanMat[i]){
                if(GetComponent<EndLessGenerator>().water)
                SetVariables();
            }
        }

        UpdateMaterial();

    }

    void UpdateMaterial(){

        for (int i = 0; i < oceanRender.Length; i++)
        {
            oceanMat[i].SetFloat("_WavesFrequency",wavesFrequency/100);
            oceanMat[i].SetFloat("_wavesSpeed",wavesSpeed/100);
            oceanMat[i].SetFloat("_WavesHeight",wavesHeigth/100);
        }

    }

}
