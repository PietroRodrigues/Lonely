using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class MapPreview : MonoBehaviour
{
   public Renderer textureRender;
   public MeshFilter meshFilterEather;
   public MeshFilter meshFilterWater;

   public enum DrawMode { NoiseMap, Mesh, FalloffMap };
   public DrawMode drawMode;

   public MeshSettings meshSettings;
   public HeightMapSettings heightMapSettings;

   public Material terrainMaterial;
   public Material waterMaterial;

   [Range(0, MeshSettings.numSupportedLODs - 1)]
   public int editorPreviewLOD;

   public bool autoUpdate;

   public void DrawMapInEditor()
   {

      HeightMap heightMap = HeightMapGenerator.GenerateHeightMap(meshSettings.numVertsPerLine, meshSettings.numVertsPerLine, heightMapSettings, Vector2.zero);

      if (drawMode == DrawMode.NoiseMap)
      {
         DrawTexture(TextureGenerator.TextureFromHeightMap(heightMap));
         SwitchMeshs(true);
      }
      else if (drawMode == DrawMode.Mesh)
      {
         DrawMeshEather(MeshGenerator.GenerateTerrenoMesh(heightMap.values, meshSettings, editorPreviewLOD));
         DrawMeshWater(MeshGenerator.GenerateWaterMesh(heightMap.values, meshSettings, editorPreviewLOD));

         SwitchMeshs(false);
      }
      else if (drawMode == DrawMode.FalloffMap)
      {
         DrawTexture(TextureGenerator.TextureFromHeightMap(new HeightMap(FalloffGenerator.GenerateFallofftMap(meshSettings.numVertsPerLine), 0, 1)));

         SwitchMeshs(false);
      }
   }

   public void DrawTexture(Texture2D texture)
   {
      textureRender.sharedMaterial.mainTexture = texture;
      textureRender.transform.localScale = new Vector3(texture.width, 1, texture.height);

   }

   public void DrawMeshEather(MeshData meshData)
   {
      meshFilterEather.sharedMesh = meshData.CreateMesh();

      meshFilterEather.gameObject.GetComponent<MeshRenderer>().material = terrainMaterial;

   }

   public void DrawMeshWater(MeshData meshData)
   {
      meshFilterWater.sharedMesh = meshData.CreateMesh();

      meshFilterWater.gameObject.GetComponent<MeshRenderer>().material = waterMaterial;
      meshFilterWater.gameObject.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

   }

   void SwitchMeshs(bool meshsHiden)
   {

      textureRender.gameObject.SetActive(meshsHiden);
      meshFilterEather.gameObject.SetActive(!meshsHiden);
      meshFilterWater.gameObject.SetActive(!meshsHiden);

   }

   void OnValuesUpdated()
   {

      if (!Application.isPlaying)
      {
         DrawMapInEditor();
      }

   }

   void OnValidate()
   {

      if (meshSettings != null)
      {
         meshSettings.OnValuesUpdated -= OnValuesUpdated;
         meshSettings.OnValuesUpdated += OnValuesUpdated;
      }

      if (heightMapSettings != null)
      {
         heightMapSettings.OnValuesUpdated -= OnValuesUpdated;
         heightMapSettings.OnValuesUpdated += OnValuesUpdated;
      }

   }


}
