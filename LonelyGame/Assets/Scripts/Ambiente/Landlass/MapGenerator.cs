using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Threading;

public class MapGenerator : MonoBehaviour
{   
    public enum DrawMode {NoiseMap, CorMap, Mesh}
    public DrawMode drawMode;

    public bool AutoUpdate;

    public const int mapCunckSize = 241;
    [Range(0,6)]
    public int levelDetail;
    public float noiseScale;

    public int octaves;
	[Range(0,1)]
    public float persistence;
    public float lacunarity;

    public int seed;
    public Vector2 offSet;

    public float meshHeightMultiplier;
    public AnimationCurve meshHeightCurve;

    public TerrenoTipo[] terrenoTipo;

    Queue<MapTheadInfo<MapData>> mapDataThreadInfoQueue = new Queue<MapTheadInfo<MapData>>();
    Queue<MapTheadInfo<MeshData>> meshDataThreadInfoQueue = new Queue<MapTheadInfo<MeshData>>();

    public void DrawMapInEditor(){
        
        MapData mapData = GeneratorMapData();
        
        MapDisplay display =  GetComponent<MapDisplay>();
        
        if(drawMode == DrawMode.NoiseMap){
            display.DrawTexture(TextureGenerator.TextureFromHeightMap(mapData.heightMap));
        }else if(drawMode == DrawMode.CorMap){
            display.DrawTexture(TextureGenerator.TextureFromColourMap(mapData.corMap,mapCunckSize,mapCunckSize));
        }else if(drawMode == DrawMode.Mesh){
            display.DrawMesh(MeshGenerator.GenerateTerrenoMesh(mapData.heightMap,meshHeightMultiplier,meshHeightCurve,levelDetail),TextureGenerator.TextureFromColourMap(mapData.corMap,mapCunckSize,mapCunckSize));
        }

    }

    public void RequestMapData(Action<MapData> callBack){

        //Aqui eu crio e atribuo uma Thread
        ThreadStart threadStart = delegate{
            MapDataThread(callBack);
        };

        //Aqui eu chamo a Thread e starto ela
        new Thread (threadStart).Start();

    }

    public void RequestMeshData(MapData mapData, Action<MeshData> callBack){
        
        //Aqui eu crio e atribuo uma Thread
        ThreadStart threadStart = delegate{
            MeshDataThread(mapData,callBack);
        };

        //Aqui eu chamo a Thread e starto ela
        new Thread (threadStart).Start();

    }

    void MapDataThread(Action<MapData> callBack){
        MapData mapData = GeneratorMapData();
        
        lock(mapDataThreadInfoQueue){
            mapDataThreadInfoQueue.Enqueue(new MapTheadInfo<MapData>(callBack, mapData));
        }
    }

    void MeshDataThread(MapData mapData, Action<MeshData> callBack){
        //Gera a malha com os dados Setados
        MeshData meshData = MeshGenerator.GenerateTerrenoMesh(mapData.heightMap,meshHeightMultiplier,meshHeightCurve,levelDetail);

        lock(meshDataThreadInfoQueue){
            meshDataThreadInfoQueue.Enqueue(new MapTheadInfo<MeshData> (callBack, meshData));
        }

    }

    private void Update() {
        if(mapDataThreadInfoQueue.Count > 0){
            for (int i = 0; i < mapDataThreadInfoQueue.Count; i++)
            {
                MapTheadInfo<MapData> theadInfo = mapDataThreadInfoQueue.Dequeue();
                theadInfo.callBack(theadInfo.parameter);
            }
        }

        if(meshDataThreadInfoQueue.Count > 0){
            for (int i = 0; i < meshDataThreadInfoQueue.Count; i++)
            {
                MapTheadInfo<MeshData> theadInfo = meshDataThreadInfoQueue.Dequeue();
                theadInfo.callBack(theadInfo.parameter);
            }
        }
    }

    MapData GeneratorMapData(){
        
        float[,] noiseMap = Noise.GenerateNoiseMap(mapCunckSize,mapCunckSize,seed,noiseScale,octaves,persistence,lacunarity,offSet);

        Color[] corMap = new Color[mapCunckSize * mapCunckSize];

        for (int y = 0; y < mapCunckSize; y++)
        { 
            for (int x = 0; x < mapCunckSize; x++)
            {
                float currentH = noiseMap[x,y];

                for (int i = 0; i < terrenoTipo.Length; i++)
                {
                    if(currentH <= terrenoTipo[i].alturaParaAplicar){
                                                    
                        corMap[y * mapCunckSize + x] = terrenoTipo[i].cor;             
                       
                        break;                        
                    }
                }
            }
                
        }

        return new MapData(noiseMap, corMap);

    }

    void OnValidate() {
		if (lacunarity < 1) {
			lacunarity = 1;
		}
		if (octaves < 0) {
			octaves = 0;
		}
	}
    
    struct MapTheadInfo<T>{
        public readonly Action<T> callBack;
        public readonly T parameter;

        public MapTheadInfo(Action<T> callBack, T parameter){

            this.callBack = callBack;
            this.parameter = parameter;

        }

    }

}

[System.Serializable]
public struct TerrenoTipo{
    public string nome;
    public float alturaParaAplicar;
    public Color cor;
}

public struct MapData{
    public readonly float[,] heightMap;
    public readonly Color[] corMap;

    public MapData(float[,] heightMap, Color[] corMap){

        this.heightMap = heightMap;
        this.corMap = corMap;

    }
}
