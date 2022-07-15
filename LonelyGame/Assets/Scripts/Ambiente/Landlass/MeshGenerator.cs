using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshGenerator
{
    public const int numSupportedLODs = 5;
    public const int numSupportedChunkSize = 9;
    public const int numSupportedFlatShadedChunkSizes = 3;
    public static readonly int[] supportedChunkSizes = {48, 72, 96, 120, 144, 168, 192, 216, 240};
    public static readonly int[] supportedFlatshadedChunkSizes = {48, 72, 96};

    public static MeshData GenerateTerrenoMesh(float[,] mapaAltura, float heightMultiplier, AnimationCurve _hCurve,int levelDetail){
        
        AnimationCurve hCurve = new AnimationCurve(_hCurve.keys);

        int meshSimpliIncrement = (levelDetail == 0)? 1 : levelDetail * 2;

        int bordSide = mapaAltura.GetLength(0);
        int meshSide = bordSide - 2 * meshSimpliIncrement;
        int meshSizeUnsimplified = bordSide - 2;

        float topLeftX = (meshSizeUnsimplified - 1)/ -2f;
        float topLeftZ = (meshSizeUnsimplified - 1)/ 2f;

        int verticesPerLine = (meshSide -1)/meshSimpliIncrement + 1;

        MeshData meshData = new MeshData(verticesPerLine);

        int[,] vertexIndicesMap = new int[bordSide,bordSide];
        int meshVertexIndex = 0;
        int bordVertexIndex = -1;

        for (int y = 0; y < bordSide; y += meshSimpliIncrement)
        {
            for (int x = 0; x < bordSide; x += meshSimpliIncrement)
            {
                bool isBorderVertex = y == 0 || y == bordSide - 1 || x == 0 || x == bordSide - 1;

                if(isBorderVertex){
                    vertexIndicesMap[x,y] = bordVertexIndex;
                    bordVertexIndex--;
                }else{
                    vertexIndicesMap[x,y] = meshVertexIndex;
                    meshVertexIndex++;
                }

            }
        }

        for (int y = 0; y < bordSide; y += meshSimpliIncrement)
        {
            for (int x = 0; x < bordSide; x += meshSimpliIncrement)
            {
                int vertexIndex = vertexIndicesMap[x,y];

                Vector2 percent = new Vector2((x - meshSimpliIncrement) / (float)meshSide,(y - meshSimpliIncrement) / (float)meshSide);

                float height = hCurve.Evaluate(mapaAltura[x,y]) * heightMultiplier;

                Vector3 vertexPosition = new Vector3(topLeftX + percent.x * meshSizeUnsimplified, height,topLeftZ - percent.y * meshSizeUnsimplified);

                meshData.AddVertex(vertexPosition,percent,vertexIndex);

                if(x < bordSide -1 && y < bordSide -1){
                    
                    int a = vertexIndicesMap[x,y];
                    int b = vertexIndicesMap[x + meshSimpliIncrement,y];
                    int c = vertexIndicesMap[x,y + meshSimpliIncrement];
                    int d = vertexIndicesMap[x + meshSimpliIncrement,y + meshSimpliIncrement];

                    meshData.AddTriangles(a,d,c);
                    meshData.AddTriangles(d,a,b);
                }

                vertexIndex++;
            }
        }

        return meshData;
         
    }


    public static MeshData GenerateWaterMesh(float[,] mapaAltura, int levelDetail){
        
        int meshSimpliIncrement = (levelDetail == 0)? 1 : levelDetail * 2;
        int bordSide = mapaAltura.GetLength(0);
        int meshSide = bordSide - 2 * meshSimpliIncrement;
        int meshSizeUnsimplified = bordSide - 2;

        float topLeftX = (meshSizeUnsimplified - 1)/ -2f;
        float topLeftZ = (meshSizeUnsimplified - 1)/ 2f;

        int verticesPerLine = (meshSide -1)/meshSimpliIncrement + 1;

        MeshData meshData = new MeshData(verticesPerLine);

        int[,] vertexIndicesMap = new int[bordSide,bordSide];
        int meshVertexIndex = 0;
        int bordVertexIndex = -1;

        
        for (int y = 0; y < bordSide; y += meshSimpliIncrement)
        {
            for (int x = 0; x < bordSide; x += meshSimpliIncrement)
            {
                bool isBorderVertex = y == 0 || y == bordSide - 1 || x == 0 || x == bordSide - 1;

                if(isBorderVertex){
                    vertexIndicesMap[x,y] = bordVertexIndex;
                    bordVertexIndex--;
                }else{
                    vertexIndicesMap[x,y] = meshVertexIndex;
                    meshVertexIndex++;
                }

            }
        }

        for (int y = 0; y < bordSide; y += meshSimpliIncrement)
        {
            for (int x = 0; x < bordSide; x += meshSimpliIncrement)
            {
                int vertexIndex = vertexIndicesMap[x,y];

                Vector2 percent = new Vector2((x - meshSimpliIncrement) / (float)meshSide,(y - meshSimpliIncrement) / (float)meshSide);

                Vector3 vertexPosition = new Vector3(topLeftX + percent.x * meshSizeUnsimplified, 0,topLeftZ - percent.y * meshSizeUnsimplified);

                meshData.AddVertex(vertexPosition,percent,vertexIndex);

                if(x < bordSide -1 && y < bordSide -1){
                    
                    int a = vertexIndicesMap[x,y];
                    int b = vertexIndicesMap[x + meshSimpliIncrement,y];
                    int c = vertexIndicesMap[x,y + meshSimpliIncrement];
                    int d = vertexIndicesMap[x + meshSimpliIncrement,y + meshSimpliIncrement];

                    meshData.AddTriangles(a,d,c);
                    meshData.AddTriangles(d,a,b);
                }

                vertexIndex++;
            }
        }

        return meshData;
         
    }

}

public class MeshData {
    Vector3[] vertices;
    int[] triangles;
    Vector2[] uvs;

    Vector3[] borderVertices;
    int[] borderTriangles;

    int trianglesIndex;
    int borderTrianglesIndex;

    public MeshData(int verticesPerLine){
        vertices = new Vector3[verticesPerLine * verticesPerLine];
        uvs = new Vector2[verticesPerLine * verticesPerLine];
        triangles = new int[(verticesPerLine - 1) *(verticesPerLine -1) * 6];

        borderVertices = new Vector3[verticesPerLine * 4 + 4];
        borderTriangles = new int[24 * verticesPerLine];
    }

    public void AddVertex(Vector3 vertexPosition, Vector3 uv, int vertexIndex){
        if(vertexIndex < 0){
            borderVertices[-vertexIndex - 1] = vertexPosition;
        }else{
            vertices[vertexIndex] = vertexPosition;
            uvs[vertexIndex] = uv;
        }
    }

    public void AddTriangles(int a, int b, int c){
        if(a < 0 || b < 0 || c < 0){
            borderTriangles[borderTrianglesIndex] = a;
            borderTriangles[borderTrianglesIndex + 1] = b;
            borderTriangles[borderTrianglesIndex + 2] = c;
            borderTrianglesIndex += 3;
        }else{
            triangles[trianglesIndex] = a;
            triangles[trianglesIndex + 1] = b;
            triangles[trianglesIndex + 2] = c;
            trianglesIndex += 3;
        }
    }

    Vector3[] CalculateNormals(){
        
        Vector3[] vertexNormals = new Vector3[vertices.Length];
        int triangleCount = triangles.Length / 3;
        for (int i = 0; i < triangleCount; i++)
        {
            int normalTrianglesIndex = i * 3;
            int vertexIndexA = triangles [normalTrianglesIndex];
            int vertexIndexB = triangles [normalTrianglesIndex + 1];
            int vertexIndexC = triangles [normalTrianglesIndex + 2];

            Vector3 triangleNormal = SurfaceNormalFromIndices(vertexIndexA,vertexIndexB,vertexIndexC);

            vertexNormals[vertexIndexA] += triangleNormal;
            vertexNormals[vertexIndexB] += triangleNormal;
            vertexNormals[vertexIndexC] += triangleNormal;
        }

        int borderTriangleCount = borderTriangles.Length / 3;
        for (int i = 0; i < borderTriangleCount; i++)
        {
            int normalTrianglesIndex = i * 3;
            int vertexIndexA = borderTriangles [normalTrianglesIndex];
            int vertexIndexB = borderTriangles [normalTrianglesIndex + 1];
            int vertexIndexC = borderTriangles [normalTrianglesIndex + 2];

            Vector3 triangleNormal = SurfaceNormalFromIndices(vertexIndexA,vertexIndexB, vertexIndexC);
            if(vertexIndexA >= 0){
                vertexNormals[vertexIndexA] += triangleNormal;
            }
            if(vertexIndexB >= 0){
                vertexNormals[vertexIndexB] += triangleNormal;
            }
            if(vertexIndexC >= 0){
            vertexNormals[vertexIndexC] += triangleNormal;
            }
        }

        for (int i = 0; i < vertexNormals.Length; i++)
        {
            vertexNormals[i].Normalize();
        }

        return vertexNormals;
        
    }

    Vector3 SurfaceNormalFromIndices(int indexA,int indexB,int indexC){
        
        Vector3 pointA = (indexA < 0)? borderVertices[-indexA -1] : vertices[indexA];
        Vector3 pointB = (indexB < 0)? borderVertices[-indexB -1] : vertices[indexB];
        Vector3 pointC = (indexC < 0)? borderVertices[-indexC -1] : vertices[indexC];

        Vector3 sideAB = pointB - pointA;
        Vector3 sideAC = pointC - pointA;

        return Vector3.Cross(sideAB, sideAC).normalized;

    }


    public Mesh CreateMesh(){
        Mesh mesh = new Mesh();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.normals = CalculateNormals();
        return mesh;
    }

}
