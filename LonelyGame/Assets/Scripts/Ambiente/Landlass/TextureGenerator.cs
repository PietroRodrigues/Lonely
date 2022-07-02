using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextureGenerator : MonoBehaviour
{
    public static Texture2D TextureFromColourMap(Color[] corMap,int w, int h){
        Texture2D texture = new Texture2D (w, h);
        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.SetPixels(corMap);
        texture.Apply();
        return texture;
    }

    public static Texture2D TextureFromHeightMap(float[,] heightMap){
        
        int w = heightMap.GetLength(0);
        int h = heightMap.GetLength(1);

        Color[] corMap = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                corMap[y * w + x] = Color.Lerp(Color.black,Color.white,heightMap[x,y]);
            }
        }

       return TextureFromColourMap(corMap, w, h);
    } 

}
