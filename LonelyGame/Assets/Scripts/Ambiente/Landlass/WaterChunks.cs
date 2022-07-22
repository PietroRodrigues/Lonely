using UnityEngine;
using UnityEngine.Rendering;

public class WaterChunck {

      public event System.Action<WaterChunck , bool> OnVisibilityChanged;
		public Vector2 coord;

		GameObject meshObj;
		Vector2 sampleCenter;
		Bounds bounds;

		MeshRenderer meshRenderer;
		MeshFilter meshFilter;

		LODInfo[] detailLevels;
		LODMesh[] lODMeshes;
		
		HeightMap heightMap;
		bool heightMapReceived;
		int previousLODIndex = -1;
        float maxViewDst;

		HeightMapSettings heightMapSettings;
		MeshSettings meshSettings;
        
      Transform viewer;

		public WaterChunck( Vector2 coord,HeightMapSettings heightMapSettings,MeshSettings meshSettings, LODInfo[] detailLevels,Transform viewer, Transform parent, Material material){
			
			this.coord = coord;
			this.viewer = viewer;
			this.heightMapSettings = heightMapSettings;
			this.meshSettings = meshSettings;

			this.detailLevels = detailLevels;

			sampleCenter = coord * meshSettings.meshWorldSideWater / meshSettings.meshScaleWater;
			Vector2 position = coord * meshSettings.meshWorldSideWater;
			bounds = new Bounds(position,Vector2.one * meshSettings.meshScaleWater);					

			meshObj = new GameObject("Water Chunk");
			meshRenderer = meshObj.AddComponent<MeshRenderer>();
			meshFilter = meshObj.AddComponent<MeshFilter>();
			meshRenderer.material = material;
			meshObj.transform.parent = parent;
			meshObj.transform.position = new Vector3(position.x,parent.position.y,position.y);
			meshObj.transform.localScale = new Vector3(meshObj.transform.localScale.x + 0.005f,1,meshObj.transform.localScale.z + 0.005f);		
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			SetVisible(false);

			lODMeshes = new LODMesh[detailLevels.Length];
			for (int i = 0; i < detailLevels.Length; i++) {
				lODMeshes[i] = new LODMesh(detailLevels[i].lod);
				lODMeshes[i].updateCallback += UpdateWaterChunk;
			}

			maxViewDst = detailLevels[detailLevels.Length - 1].visibleDstThreshold;

		}

        public void Load(){
            ThreadDataRequest.RequestData(() => HeightMapGenerator.GenerateHeightMap(meshSettings.numVertsPerLineWater,meshSettings.numVertsPerLineWater,heightMapSettings,sampleCenter), OnHeightMapReceived);
        }

		public void SetVisible(bool visible) {
			meshObj.SetActive (visible);
		}

		public bool IsVisible() {
			return meshObj.activeSelf;
		}

		void OnHeightMapReceived(object heightMapObject) {
			this.heightMap = (HeightMap)heightMapObject;
			heightMapReceived = true;

			UpdateWaterChunk ();
		}

        Vector2 viewerPositin{
            get {
                return new Vector2(viewer.position.x,viewer.position.z);
            }
        }

		public void UpdateWaterChunk() {
			if (heightMapReceived) {
				float viewerDstFromNearestEdge = Mathf.Sqrt (bounds.SqrDistance (viewerPositin));

				bool wasVisible = IsVisible();
				bool visible = viewerDstFromNearestEdge <= maxViewDst;

				if (visible) {
					int lodIndex = 0;

					for (int i = 0; i < detailLevels.Length - 1; i++) {
						if (viewerDstFromNearestEdge > detailLevels [i].visibleDstThreshold) {
							lodIndex = i + 1;
						} else {
							break;
						}
					}

					if (lodIndex != previousLODIndex) {
						LODMesh lodMesh = lODMeshes [lodIndex];
						if (lodMesh.hasMesh) {
							previousLODIndex = lodIndex;
							meshFilter.mesh = lodMesh.mesh;
						} else if (!lodMesh.hasRequestedMesh) {
							lodMesh.RequestMesh (heightMap, meshSettings);
						}
					}

				}
				
				if(wasVisible != visible){				
					SetVisible (visible);
                    if(OnVisibilityChanged != null){
                        OnVisibilityChanged(this,visible);
                    }
				}
			}
		}

      class LODMesh {

		public Mesh mesh;
		public bool hasRequestedMesh;
		public bool hasMesh;
		int lod;
		public event System.Action updateCallback;

		public LODMesh(int lod) {
			this.lod = lod;
		}

		void OnMeshDataReceived(object meshDataObject) {
			mesh = ((MeshDataWater)meshDataObject).CreateMesh();
			hasMesh = true;

			updateCallback ();
		}

		public void RequestMesh(HeightMap heightMap, MeshSettings meshSettings) {
			hasRequestedMesh = true;
			ThreadDataRequest.RequestData(() => MeshGeneratorWater.GenerateWaterMesh(heightMap.values,meshSettings, lod), OnMeshDataReceived);
		}

	}

}
