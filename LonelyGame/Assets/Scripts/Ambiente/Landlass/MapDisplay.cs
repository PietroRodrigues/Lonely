using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapDisplay : MonoBehaviour
{
    public Renderer render;
    
    public void DrawNoiseMap(float[,] noiseMap){

        int w = noiseMap.GetLength(0);
        int h = noiseMap.GetLength(1);

        Texture2D texture = new Texture2D(w,h);

        Color[] colorMap = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                colorMap[y * w + x] = Color.Lerp(Color.black,Color.white,noiseMap[x,y]);
            }
        }

        texture.SetPixels(colorMap);
        texture.Apply();

        render.sharedMaterial.mainTexture = texture;
        render.transform.localScale = new Vector3(w,1,h);

    }

}
