using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Noise
{

    public static float[,] GenerateNoiseMap(int mapW,int mapH,int seed,float scale, int octaves, float persistence, float lacunarity, Vector2 offSet){
        
        float[,] noiseMap = new float[mapW,mapH];

        System.Random prng = new System.Random(seed);
        Vector2[] octaveOffsets = new Vector2[octaves];
        for (int i = 0; i < octaves; i++)
        {
            float offSetX = prng.Next(-100000, 100000) + offSet.x;
            float offSetY = prng.Next(-100000, 100000) + offSet.y;
            octaveOffsets[i] = new Vector2(offSetX,offSetY);
        }

        if(scale <= 0){
            scale = 0.0001f;
        }

        float halfH = mapH / 2f;
        float halfW = mapW / 2f;

        float maxNoiseH = float.MinValue;
        float minNoiseH = float.MaxValue;
        
        for (int y = 0; y < mapH; y++)
        {
            for (int x = 0; x < mapW; x++)
            {
                float amplitude = 1;
                float frequency = 1;
                float noiseH = 0;
                
                for (int i = 0; i < octaves; i++)
                {
                    float sampleX = (x - halfW) / scale * frequency + octaveOffsets[i].x;
                    float sampleY = (y - halfH) / scale * frequency + octaveOffsets[i].y;

                    float perlinValue = Mathf.PerlinNoise(sampleX,sampleY) * 2 - 1;
                    noiseH += perlinValue * amplitude;

                    amplitude *= persistence;
                    frequency *= lacunarity;
                }

                if(noiseH > maxNoiseH){
                    maxNoiseH = noiseH;                 
                }else if(noiseH < minNoiseH){
                    minNoiseH = noiseH;                   
                }
                noiseMap[x,y] = noiseH;

            }
        }

        for (int y = 0; y < mapH; y++)
        {
            for (int x = 0; x < mapW; x++)
            {
                noiseMap[x,y] = Mathf.InverseLerp(minNoiseH,maxNoiseH,noiseMap[x,y]);
            }
        }

        return noiseMap;

    }

}
