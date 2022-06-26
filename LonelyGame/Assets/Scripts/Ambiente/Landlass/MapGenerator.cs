using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    public bool AutoUpdate;
    public int mapW;
    public int mapH;
    public float noiseScale;

    public int octaves;
	[Range(0,1)]
    public float persistence;
    public float lacunarity;

    public int seed;
    public Vector2 offSet;

    public void GeneratorMap(){
        
        float[,] noiseMap = Noise.GenerateNoiseMap(mapW,mapH,seed,noiseScale,octaves,persistence,lacunarity,offSet);
        
        MapDisplay display =  GetComponent<MapDisplay>();
        display.DrawNoiseMap(noiseMap);

    }

    void OnValidate() {
		if (mapW < 1) {
			mapW = 1;
		}
		if (mapH < 1) {
			mapH = 1;
		}
		if (lacunarity < 1) {
			lacunarity = 1;
		}
		if (octaves < 0) {
			octaves = 0;
		}
	}

}
