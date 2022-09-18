using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.Rendering;

public class ObjData{
    public Vector3 pos;
    public Vector3 scale;
    public Quaternion rot;

    public Matrix4x4 matrix
    {
        get{
            return Matrix4x4.TRS(pos,rot,scale);
        }
    }

    public ObjData(Vector3 pos,Vector3 scale, Quaternion rot){

        this.pos = pos;
        this.scale = scale;
        this.rot = rot; 

    }

}

public class SpawClouds : MonoBehaviour
{
    public int instancesAmont;
    public Vector3 maxPos;
    public float maxScale; 
    public Mesh objMesh;
    public Material objMat;

    private List<List<ObjData>> batches = new List<List<ObjData>>();
    
    // void Start()
    // {
    //     if(!areaRedonda){
    //         for (int i = 0; i < cloudAmount; i++)
    //         {
    //             Vector3 spawPos = new Vector3(Random.Range(transform.position.x - spawArea , transform.position.x + spawArea),Random.Range(spawHeight - heightVariation , spawHeight + heightVariation),Random.Range(transform.position.z - spawArea , transform.position.z + spawArea));
    //             Instantiate(cloudObject, spawPos, Quaternion.identity, this.transform);
    //         }
    //     }else{
    //         for (int i = 0; i < cloudAmount; i++)
    //         {
    //             Vector3 spawPos = new Vector3(Random.insideUnitCircle.x * spawArea,Random.Range(spawHeight - heightVariation , spawHeight + heightVariation),Random.insideUnitCircle.y  * spawArea);
    //             Instantiate(cloudObject, spawPos, Quaternion.identity, this.transform);
    //         }
    //     }
    // }

    void Start()
    {
        int batchIndexNum = 0;
        List<ObjData> currBatch = new List<ObjData>();
        for (int i = 0; i < instancesAmont; i++)
        {
            AddObj(currBatch,i);
            batchIndexNum++;
            if(batchIndexNum >= 1000){
                batches.Add(currBatch);
                currBatch = BuildNewBatch();
                batchIndexNum = 0;
            }
        }
    }

    private void Update() {
        RendererGraph();
    }

    private void AddObj(List<ObjData> currBatch, int i){

        Vector3 scale = new Vector3(Random.Range(maxScale/2, maxScale),Random.Range(maxScale/2, maxScale),Random.Range(maxScale/2, maxScale));

        Vector3 position = new Vector3(Random.Range(-maxPos.x, maxPos.x),Random.Range(-maxPos.y + transform.position.y, maxPos.y + transform.position.y),Random.Range(-maxPos.z, maxPos.z));
       
        currBatch.Add(new ObjData(position,scale, Quaternion.identity));
        
    }

    private List<ObjData> BuildNewBatch(){
        return new List<ObjData>();
    }

    private void RendererGraph(){

        foreach (var batch in batches)
        {
            Graphics.DrawMeshInstanced(objMesh,0,objMat,batch.Select((a) => a.matrix).ToList(),null,ShadowCastingMode.Off,true,LayerMask.NameToLayer("Clouds"));

        }
    }
}
