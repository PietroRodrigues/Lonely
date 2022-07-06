using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshGenerator
{
    public static MeshData GenerateTerrenoMesh(float[,] mapaAltura, float heightMultiplier, AnimationCurve _hCurve,int levelDetail){
        
        AnimationCurve hCurve = new AnimationCurve(_hCurve.keys);
        int w = mapaAltura.GetLength(0);
        int h = mapaAltura.GetLength(1);
        float topLeftX = (w - 1)/ -2f;
        float topLeftZ = (h - 1)/ 2f;

        int meshSimpliIncrement = (levelDetail == 0)? 1 : levelDetail * 2;
        int verticesPerLine = (w -1)/meshSimpliIncrement + 1;

        MeshData meshData = new MeshData(verticesPerLine,verticesPerLine);
        int vertexIndex = 0;

        for (int y = 0; y < h; y += meshSimpliIncrement)
        {
            for (int x = 0; x < w; x += meshSimpliIncrement)
            {               
                meshData.vertices[vertexIndex] = new Vector3(topLeftX + x, hCurve.Evaluate(mapaAltura[x,y]) * heightMultiplier,topLeftZ - y);
            
                meshData.uvs[vertexIndex] = new Vector2(x/(float)w,y/(float)h);

                if(x < w -1 && y < h -1){
                    meshData.AddTriangles(vertexIndex, vertexIndex + verticesPerLine + 1, vertexIndex + verticesPerLine);
                    meshData.AddTriangles(vertexIndex + verticesPerLine + 1, vertexIndex, vertexIndex + 1);
                }

                vertexIndex++;
            }
        }

        return meshData;
         
    }


    public static MeshData GenerateWaterMesh(float[,] mapaAltura, int levelDetail){
        
        int w = mapaAltura.GetLength(0);
        int h = mapaAltura.GetLength(1);
        float topLeftX = (w - 1)/ -2f;
        float topLeftZ = (h - 1)/ 2f;

        int meshSimpliIncrement = (levelDetail == 0)? 1 : levelDetail * 2;
        int verticesPerLine = (w -1)/meshSimpliIncrement + 1;

        MeshData meshData = new MeshData(verticesPerLine,verticesPerLine);
        int vertexIndex = 0;

        for (int y = 0; y < h; y += meshSimpliIncrement)
        {
            for (int x = 0; x < w; x += meshSimpliIncrement)
            {               
                meshData.vertices[vertexIndex] = new Vector3(topLeftX + x, 0,topLeftZ - y);
            
                meshData.uvs[vertexIndex] = new Vector2(x/(float)w,y/(float)h);

                if(x < w -1 && y < h -1){
                    meshData.AddTriangles(vertexIndex, vertexIndex + verticesPerLine + 1, vertexIndex + verticesPerLine);
                    meshData.AddTriangles(vertexIndex + verticesPerLine + 1, vertexIndex, vertexIndex + 1);
                }

                vertexIndex++;
            }
        }

        return meshData;
         
    }

}

public class MeshData {
    public Vector3[] vertices;
    public int[] triangles;
    public Vector2[] uvs;

    int trianglesIndex;

    public MeshData(int meshW, int meshH){
        vertices = new Vector3[meshW * meshH];
        uvs = new Vector2[meshW * meshH];
        triangles = new int[(meshW - 1) *(meshH -1) * 6];
    }

    public void AddTriangles(int a, int b, int c){
        triangles[trianglesIndex] = a;
        triangles[trianglesIndex + 1] = b;
        triangles[trianglesIndex + 2] = c;
        trianglesIndex += 3;
    }

    public Mesh CreateMesh(){
        Mesh mesh = new Mesh();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        return mesh;
    }

}
