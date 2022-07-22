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
   public int editorPreviewLODEather;

   [Range(0, MeshSettings.numSupportedLODs - 1)]
   public int editorPreviewLODWater;

   public bool autoUpdate;

   public void DrawMapInEditor()
   {

      HeightMap heightMapEather = HeightMapGenerator.GenerateHeightMap(meshSettings.numVertsPerLineEather, meshSettings.numVertsPerLineEather, heightMapSettings, Vector2.zero);

      HeightMap heightMapWater = HeightMapGenerator.GenerateHeightMap(meshSettings.numVertsPerLineWater, meshSettings.numVertsPerLineWater, heightMapSettings, Vector2.zero);

      if (drawMode == DrawMode.NoiseMap)
      {
         DrawTexture(TextureGenerator.TextureFromHeightMap(heightMapEather));
         SwitchMeshs(true);
      }
      else if (drawMode == DrawMode.Mesh)
      {
         DrawMeshEather(MeshGeneratorEather.GenerateTerrainMesh(heightMapEather.values, meshSettings, editorPreviewLODEather));
         DrawMeshWater(MeshGeneratorWater.GenerateWaterMesh(heightMapWater.values, meshSettings, editorPreviewLODWater));

         SwitchMeshs(false);
      }
      else if (drawMode == DrawMode.FalloffMap)
      {
         DrawTexture(TextureGenerator.TextureFromHeightMap(new HeightMap(FalloffGenerator.GenerateFallofftMap(meshSettings.numVertsPerLineEather), 0, 1)));

         SwitchMeshs(true);
      }
   }

   public void DrawTexture(Texture2D texture)
   {
      textureRender.sharedMaterial.mainTexture = texture;
      textureRender.transform.localScale = new Vector3(texture.width, 1, texture.height) / 10;

   }

   public void DrawMeshEather(MeshDataEather meshData)
   {
      meshFilterEather.sharedMesh = meshData.CreateMesh();

      meshFilterEather.gameObject.GetComponent<MeshRenderer>().material = terrainMaterial;

   }

   public void DrawMeshWater(MeshDataWater meshData)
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
