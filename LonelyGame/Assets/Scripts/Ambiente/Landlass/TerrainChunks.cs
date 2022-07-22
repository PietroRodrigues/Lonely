using UnityEngine;


public class TerrainChunk
{

   const float colliderGenerationDistanceThreshold = 5;
   public event System.Action<TerrainChunk, bool> OnVisibilityChanged;
   public Vector2 coord;

   GameObject meshObject;
   Vector2 sampleCenter;
   Bounds bounds;

   MeshRenderer meshRenderer;
   MeshFilter meshFilter;
   MeshCollider meshCollider;

   LODInfo[] detailLevels;
   LODMesh[] lodMeshes;
   int collisionLODindex;

   HeightMap heightMap;
   bool heightMapReceived;
   int previousLODIndex = -1;
   bool hesSetCollider;
   float maxViewDst;

   HeightMapSettings heightMapSettings;
   MeshSettings meshSettings;

   Transform viewer;

   public TerrainChunk(Vector2 coord, HeightMapSettings heightMapSettings, MeshSettings meshSettings, LODInfo[] detailLevels, int colliderLODindex, Transform viewer, Transform parent, Material eatherMaterial)
   {

      this.coord = coord;
      this.detailLevels = detailLevels;
      this.collisionLODindex = colliderLODindex;
      this.heightMapSettings = heightMapSettings;
      this.meshSettings = meshSettings;
      this.viewer = viewer;

      sampleCenter = coord * meshSettings.meshWorldSideEather / meshSettings.meshScaleEather;
      Vector2 position = coord * meshSettings.meshWorldSideEather;
      bounds = new Bounds(position, Vector2.one * meshSettings.meshScaleEather);

      meshObject = new GameObject("Terrain Chunk");
      meshRenderer = meshObject.AddComponent<MeshRenderer>();
      meshFilter = meshObject.AddComponent<MeshFilter>();
      meshCollider = meshObject.AddComponent<MeshCollider>();
      meshRenderer.material = eatherMaterial;
      meshObject.transform.parent = parent;
      meshObject.transform.position = new Vector3(position.x, parent.position.y, position.y);
      SetVisible(false);

      lodMeshes = new LODMesh[detailLevels.Length];
      for (int i = 0; i < detailLevels.Length; i++)
      {
         lodMeshes[i] = new LODMesh(detailLevels[i].lod);
         lodMeshes[i].updateCallback += UpdateTerrainChunk;
         if (i == colliderLODindex)
         {
            lodMeshes[i].updateCallback += UpdateCollisionMesh;
         }
      }

      maxViewDst = detailLevels[detailLevels.Length - 1].visibleDstThreshold;

   }

   public void Load()
   {
      ThreadDataRequest.RequestData(() => HeightMapGenerator.GenerateHeightMap(meshSettings.numVertsPerLineEather, meshSettings.numVertsPerLineEather, heightMapSettings, sampleCenter), OnHeightMapReceived);
   }


   void OnHeightMapReceived(object heightMapObject)
   {
      this.heightMap = (HeightMap)heightMapObject;
      heightMapReceived = true;

      UpdateTerrainChunk();
   }

   Vector2 viewerPositin
   {
      get
      {
         return new Vector2(viewer.position.x, viewer.position.z);
      }
   }

   public void UpdateTerrainChunk()
   {
      if (heightMapReceived)
      {
         float viewerDstFromNearestEdge = Mathf.Sqrt(bounds.SqrDistance(viewerPositin));

         bool wasVisible = IsVisible();
         bool visible = viewerDstFromNearestEdge <= maxViewDst;

         if (visible)
         {
            int lodIndex = 0;

            for (int i = 0; i < detailLevels.Length - 1; i++)
            {
               if (viewerDstFromNearestEdge > detailLevels[i].visibleDstThreshold)
               {
                  lodIndex = i + 1;
               }
               else
               {
                  break;
               }
            }

            if (lodIndex != previousLODIndex)
            {
               LODMesh lodMesh = lodMeshes[lodIndex];
               if (lodMesh.hasMesh)
               {
                  previousLODIndex = lodIndex;
                  meshFilter.mesh = lodMesh.mesh;

               }
               else if (!lodMesh.hasRequestedMesh)
               {
                  lodMesh.RequestMesh(heightMap, meshSettings);
               }
            }

         }

         if (wasVisible != visible)
         {
            SetVisible(visible);
            if (OnVisibilityChanged != null)
            {
               OnVisibilityChanged(this, visible);
            }
         }
      }
   }

   public void UpdateCollisionMesh()
   {
      if (!hesSetCollider)
      {
         float sqrDistaceFromViewerToEdge = bounds.SqrDistance(viewerPositin);

         if (sqrDistaceFromViewerToEdge < detailLevels[collisionLODindex].sqrVisibleDstThreshold)
         {
            if (!lodMeshes[collisionLODindex].hasRequestedMesh)
            {
               lodMeshes[collisionLODindex].RequestMesh(heightMap, meshSettings);
            }
         }

         if (sqrDistaceFromViewerToEdge < colliderGenerationDistanceThreshold * colliderGenerationDistanceThreshold)
         {
            if (lodMeshes[collisionLODindex].hasMesh)
            {
               meshCollider.sharedMesh = lodMeshes[collisionLODindex].mesh;
               hesSetCollider = true;
            }
         }
      }
   }

   public void SetVisible(bool visible)
   {
      meshObject.SetActive(visible);
   }

   public bool IsVisible()
   {
      return meshObject.activeSelf;
   }

   class LODMesh
   {

      public Mesh mesh;
      public bool hasRequestedMesh;
      public bool hasMesh;
      int lod;
      public event System.Action updateCallback;

      public LODMesh(int lod)
      {
         this.lod = lod;
      }

      void OnMeshDataReceived(object meshDataObject)
      {
         mesh = ((MeshDataEather)meshDataObject).CreateMesh();
         hasMesh = true;

         updateCallback();
      }

      public void RequestMesh(HeightMap heightMap, MeshSettings meshSettings)
      {
         hasRequestedMesh = true;
         ThreadDataRequest.RequestData(() => MeshGeneratorEather.GenerateTerrainMesh(heightMap.values, meshSettings, lod), OnMeshDataReceived);
      }

   }

}
