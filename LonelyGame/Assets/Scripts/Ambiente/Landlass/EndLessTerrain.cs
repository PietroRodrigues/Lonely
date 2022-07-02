using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndLessTerrain : MonoBehaviour
{
    public bool Oceam = false;

    public const float maxViewDist = 450;
    public Transform viewr;
    public Material TerrainMaterial;
    public Material waterMaterial;

    public static Vector2 viewrPos;
    static MapGenerator mapGenerator;
    int chunckSize;
    int chunckVisibleInViewDist;


    Dictionary<Vector2 , TerrainChunck> terrainChunckDictionary = new Dictionary<Vector2, TerrainChunck>();
    List<TerrainChunck> terrainChuncksVisiblesLastUpdate = new List<TerrainChunck>();


    private void Start() {
        mapGenerator = FindObjectOfType<MapGenerator>();
        chunckSize = MapGenerator.mapCunckSize - 1;
        chunckVisibleInViewDist = Mathf.RoundToInt(maxViewDist / chunckSize);
    }

    private void Update() {
        viewrPos = new Vector2(viewr.position.x,viewr.position.z);
        UpdateVisiblesChucks();
    }

    void UpdateVisiblesChucks(){

        for (int i = 0; i < terrainChuncksVisiblesLastUpdate.Count; i++)
        {
            terrainChuncksVisiblesLastUpdate[i].SetVisible(false);
        }

        terrainChuncksVisiblesLastUpdate.Clear();

        int currentChuckCoordX = Mathf.RoundToInt(viewrPos.x / chunckSize);
        int currentChuckCoordY = Mathf.RoundToInt(viewrPos.y / chunckSize);

        for (int yOffSet = -chunckVisibleInViewDist; yOffSet <= chunckVisibleInViewDist; yOffSet++)
        {
            for (int xOffSet = -chunckVisibleInViewDist; xOffSet <= chunckVisibleInViewDist; xOffSet++){

                Vector2 viewChunkCoord = new Vector2(currentChuckCoordX + xOffSet, currentChuckCoordY + yOffSet);

                if(terrainChunckDictionary.ContainsKey(viewChunkCoord)){
                    terrainChunckDictionary[viewChunkCoord].UpdateTerrainChunck();
                    if(terrainChunckDictionary[viewChunkCoord].IsVisible()){
                        terrainChuncksVisiblesLastUpdate.Add(terrainChunckDictionary[viewChunkCoord]);
                    }
                    
                }else{
                    terrainChunckDictionary.Add(viewChunkCoord, new TerrainChunck(viewChunkCoord,chunckSize,transform,Oceam,TerrainMaterial,waterMaterial));
                }

            }
            
        }

    }

    public class TerrainChunck{

        GameObject meshObj;
        Vector2 position;
        Bounds bounds;

        MeshRenderer meshRenderer;
        MeshFilter meshFilter;

        public TerrainChunck(Vector2 coord, int size, Transform pai,bool oceam, Material terrainMaterial, Material waterMaterial){
            position = coord * size;
            bounds = new Bounds(position, Vector2.one * size);
            Vector3 posV3 = new Vector3(position.x,0,position.y);
            
            //Aqui desenha os Planos / malhas do terreno

            //meshObj = GameObject.CreatePrimitive(PrimitiveType.Plane);
            meshObj = new GameObject("chunck");
            meshFilter = meshObj.AddComponent<MeshFilter>();
            meshRenderer = meshObj.AddComponent<MeshRenderer>();            
            meshRenderer.sharedMaterial = (oceam)? waterMaterial : terrainMaterial;
            meshObj.transform.position = posV3;
            //meshObj.transform.localScale = Vector3.one * size / 10f;

            SetVisible(false);

            mapGenerator.RequestMapData(OnMapDataReceived);

        }

        void OnMapDataReceived(MapData mapData){
            mapGenerator.RequestMeshData(mapData, OnMeshDataReceived);
        }

        void OnMeshDataReceived(MeshData meshData){
                    
            meshFilter.mesh = meshData.CreateMesh();
        }

        public void UpdateTerrainChunck() {
            float viewrDistFromNearestEdge = Mathf.Sqrt(bounds.SqrDistance(viewrPos));
            bool visible = viewrDistFromNearestEdge <= maxViewDist;

            SetVisible(visible);

        }

        public void SetVisible(bool visible){
            meshObj.SetActive(visible);
        }

        public bool IsVisible(){
            return  meshObj.activeSelf;
        }

    }

}
