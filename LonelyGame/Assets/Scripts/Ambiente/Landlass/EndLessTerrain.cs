using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class EndLessTerrain : MonoBehaviour
{
	public const float scale = 5f;
	
   const float viewerMoveThresholdForChunkUpdate = 25f;
	const float sqrViewerMoveThresholdForChunkUpdate = viewerMoveThresholdForChunkUpdate * viewerMoveThresholdForChunkUpdate;

	public LODInfo[] detailLevelsEather;
	public LODInfo[] detailLevelsWater;
	public static float maxViewDstEather;
	public static float maxViewDstWater;

	public Transform viewer;
	public Material mapMaterial;
   public Material waterMaterial;

	public static Vector2 viewerPositionEather;
	public static Vector2 viewerPositionWater;
	Vector2 viewerPositionOld;
	Vector2 viewerPositionOldEather;

	static MapGenerator mapGenerator;
	int chunkSize;
	int chunksVisibleInViewDstEather;
	int chunksVisibleInViewDstWater;

	Dictionary<Vector2, TerrainChunk> terrainChunkDictionary = new Dictionary<Vector2, TerrainChunk>();
	Dictionary<Vector2, WaterChunck> waterChunckDictionary = new Dictionary<Vector2, WaterChunck>();

	static List<TerrainChunk> terrainChunksVisibleLastUpdate = new List<TerrainChunk>();
	static List<WaterChunck> waterChunksVisibleLastUpdate = new List<WaterChunck>();

	public Transform water;
	public Transform terra;

	void Start() {

		mapGenerator = FindObjectOfType<MapGenerator> ();

		maxViewDstEather = detailLevelsEather [detailLevelsEather.Length - 1].visibleDstThreshold;
		maxViewDstWater = detailLevelsWater [detailLevelsWater.Length - 1].visibleDstThreshold;

		chunkSize = MapGenerator.mapChunkSize - 1;
		
		chunksVisibleInViewDstEather = Mathf.RoundToInt(maxViewDstEather / chunkSize);
		chunksVisibleInViewDstWater = Mathf.RoundToInt(maxViewDstWater / chunkSize);

		UpdateVisibleChunks ();
	}

	void Update() {
		viewerPositionEather = new Vector2 (viewer.position.x, viewer.position.z) / scale;
		viewerPositionWater = new Vector2 (viewer.position.x, viewer.position.z);

		if ((viewerPositionOldEather - viewerPositionEather).sqrMagnitude > sqrViewerMoveThresholdForChunkUpdate) {
			viewerPositionOldEather = viewerPositionEather;
			UpdateVisibleChunks ();
		}

		if ((viewerPositionOldEather - viewerPositionWater).sqrMagnitude > sqrViewerMoveThresholdForChunkUpdate) {
			viewerPositionOldEather = viewerPositionWater;
			UpdateVisibleChunks ();
		}

	}
		
	void UpdateVisibleChunks() {

		for (int i = 0; i < terrainChunksVisibleLastUpdate.Count; i++) {
			terrainChunksVisibleLastUpdate [i].SetVisible (false);
		}
		terrainChunksVisibleLastUpdate.Clear ();
		
		for (int i = 0; i < waterChunksVisibleLastUpdate.Count; i++) {
			waterChunksVisibleLastUpdate [i].SetVisible (false);
		}
		waterChunksVisibleLastUpdate.Clear ();
			
		int currentChunkCoordEatherX = Mathf.RoundToInt (viewerPositionEather.x / chunkSize);
		int currentChunkCoordEatherY = Mathf.RoundToInt (viewerPositionEather.y / chunkSize);

		for (int yOffset = -chunksVisibleInViewDstEather; yOffset <= chunksVisibleInViewDstEather; yOffset++) {
			for (int xOffset = -chunksVisibleInViewDstEather; xOffset <= chunksVisibleInViewDstEather; xOffset++) {
				Vector2 viewedChunkCoord = new Vector2 (currentChunkCoordEatherX + xOffset, currentChunkCoordEatherY + yOffset);

				if (terrainChunkDictionary.ContainsKey (viewedChunkCoord)) {
					terrainChunkDictionary [viewedChunkCoord].UpdateTerrainChunk ();
				} else {
					terrainChunkDictionary.Add (viewedChunkCoord, new TerrainChunk (viewedChunkCoord, chunkSize, detailLevelsEather, terra, mapMaterial));
				}
				
			}
		}

		int currentChunkCoordWaterX = Mathf.RoundToInt (viewerPositionWater.x / chunkSize);
		int currentChunkCoordWaterY = Mathf.RoundToInt (viewerPositionWater.y / chunkSize);

		for (int yOffset = -chunksVisibleInViewDstWater; yOffset <= chunksVisibleInViewDstWater; yOffset++) {
			for (int xOffset = -chunksVisibleInViewDstWater; xOffset <= chunksVisibleInViewDstWater; xOffset++) {
				Vector2 viewedChunkCoord = new Vector2 (currentChunkCoordWaterX + xOffset, currentChunkCoordWaterY + yOffset);

				if (waterChunckDictionary.ContainsKey (viewedChunkCoord)) {
					waterChunckDictionary [viewedChunkCoord].UpdateWaterChunk ();
				} else {
					waterChunckDictionary.Add (viewedChunkCoord, new WaterChunck (viewedChunkCoord, chunkSize, detailLevelsWater, water, waterMaterial));
				}				
			}
		}
	}

	public class WaterChunck {

		GameObject meshObj;
		Vector2 pos;
		Bounds bounds;

		MeshRenderer meshRenderer;
		MeshFilter meshFilter;

		LODInfo[] detailLevels;
		LODMesh[] lODMeshes;
		
		MapData mapData;
		bool mapDataReceived;
		int previousLODIndex = -1;

		public WaterChunck( Vector2 coord, int size, LODInfo[] detailLevels, Transform parent, Material material){

			this.detailLevels = detailLevels;

			pos = coord * size;
			bounds = new Bounds(pos,Vector2.one * size);
			Vector3 positionV3 = new Vector3(pos.x,parent.position.y,pos.y);		

			meshObj = new GameObject("Water Chunk");
			meshRenderer = meshObj.AddComponent<MeshRenderer>();
			meshFilter = meshObj.AddComponent<MeshFilter>();
			meshRenderer.material = material;
			meshObj.transform.position = positionV3;
			meshObj.transform.parent = parent;
			meshObj.transform.localScale = Vector3.one;				
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;

			SetVisible(false);

			lODMeshes = new LODMesh[detailLevels.Length];
			for (int i = 0; i < detailLevels.Length; i++) {
				lODMeshes[i] = new LODMesh(detailLevels[i].lod, true, UpdateWaterChunk);
			}

			mapGenerator.RequestMapData(pos,OnMapDataReceived);

		}

		public void SetVisible(bool visible) {
			meshObj.SetActive (visible);
		}

		public bool IsVisible() {
			return meshObj.activeSelf;
		}

		void OnMapDataReceived(MapData mapData) {
			this.mapData = mapData;
			mapDataReceived = true;

			Texture2D texture = TextureGenerator.TextureFromColourMap (mapData.colourMap, MapGenerator.mapChunkSize, MapGenerator.mapChunkSize);
			meshRenderer.material.mainTexture = texture;

			UpdateWaterChunk ();
		}

		public void UpdateWaterChunk() {
			if (mapDataReceived) {
				float viewerDstFromNearestEdge = Mathf.Sqrt (bounds.SqrDistance (viewerPositionWater));
				bool visible = viewerDstFromNearestEdge <= maxViewDstWater;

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
							lodMesh.RequestMesh (mapData);
						}
					}

					waterChunksVisibleLastUpdate.Add(this);

				}

				SetVisible (visible);
			}
		}

	}

	public class TerrainChunk {

		GameObject meshObject;
		Vector2 position;
		Bounds bounds;

		MeshRenderer meshRenderer;
		MeshFilter meshFilter;
		MeshCollider meshCollider;

		LODInfo[] detailLevels;
		LODMesh[] lodMeshes;
		LODMesh collisionLODMesh;

		MapData mapData;
		bool mapDataReceived;
		int previousLODIndex = -1;

		public TerrainChunk(Vector2 coord, int size, LODInfo[] detailLevels, Transform parent, Material material) {
			this.detailLevels = detailLevels;

			position = coord * size;
			bounds = new Bounds(position,Vector2.one * size);
			Vector3 positionV3 = new Vector3(position.x,parent.position.y,position.y);		

			meshObject = new GameObject("Terrain Chunk");
			meshRenderer = meshObject.AddComponent<MeshRenderer>();
			meshFilter = meshObject.AddComponent<MeshFilter>();
			meshCollider = meshObject.AddComponent<MeshCollider>();
			meshRenderer.material = material;
			meshObject.transform.position = positionV3 * scale;
			meshObject.transform.parent = parent;
			meshObject.transform.localScale = Vector3.one * scale;				

			SetVisible(false);

			lodMeshes = new LODMesh[detailLevels.Length];
			for (int i = 0; i < detailLevels.Length; i++) {
				lodMeshes[i] = new LODMesh(detailLevels[i].lod,false, UpdateTerrainChunk);
				if(detailLevels[i].useColiders){
					collisionLODMesh = lodMeshes[i];
				}
			}

			mapGenerator.RequestMapData(position,OnMapDataReceived);
		}

		void OnMapDataReceived(MapData mapData) {
			this.mapData = mapData;
			mapDataReceived = true;

			Texture2D texture = TextureGenerator.TextureFromColourMap (mapData.colourMap, MapGenerator.mapChunkSize, MapGenerator.mapChunkSize);
			meshRenderer.material.mainTexture = texture;

			UpdateTerrainChunk ();
		}

		public void UpdateTerrainChunk() {
			if (mapDataReceived) {
				float viewerDstFromNearestEdge = Mathf.Sqrt (bounds.SqrDistance (viewerPositionEather));
				bool visible = viewerDstFromNearestEdge <= maxViewDstEather;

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
						LODMesh lodMesh = lodMeshes [lodIndex];
						if (lodMesh.hasMesh) {
							previousLODIndex = lodIndex;
							meshFilter.mesh = lodMesh.mesh;

						} else if (!lodMesh.hasRequestedMesh) {
							lodMesh.RequestMesh (mapData);
						}
					}
					
					if(lodIndex == 0){
						if(collisionLODMesh.hasMesh){
							meshCollider.sharedMesh = collisionLODMesh.mesh;
						}else if(!collisionLODMesh.hasRequestedMesh){
							collisionLODMesh.RequestMesh(mapData);
						}
					}

					terrainChunksVisibleLastUpdate.Add(this);

				}

				SetVisible (visible);
			}
		}

		public void SetVisible(bool visible) {
			meshObject.SetActive (visible);
		}

		public bool IsVisible() {
			return meshObject.activeSelf;
		}

	}

	class LODMesh {

		public Mesh mesh;
		public bool hasRequestedMesh;
		public bool hasMesh;
		int lod;
		System.Action updateCallback;
		bool waterChunck;



		public LODMesh(int lod, bool waterChunck, System.Action updateCallback) {
			this.lod = lod;
			this.updateCallback = updateCallback;
			this.waterChunck = waterChunck;
		}

		void OnMeshDataReceived(MeshData meshData) {
			mesh = meshData.CreateMesh ();
			hasMesh = true;

			updateCallback ();
		}

		public void RequestMesh(MapData mapData) {
			hasRequestedMesh = true;
			mapGenerator.RequestMeshData (mapData, lod, waterChunck, OnMeshDataReceived);
		}

	}

	[System.Serializable]
	public struct LODInfo {
		public int lod;
		public float visibleDstThreshold;
		public bool useColiders;
	}

}