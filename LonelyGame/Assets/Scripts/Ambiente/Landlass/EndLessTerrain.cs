using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class EndLessTerrain : MonoBehaviour
{
	
   const float viewerMoveThresholdForChunkUpdate = 25f;
	const float sqrViewerMoveThresholdForChunkUpdate = viewerMoveThresholdForChunkUpdate * viewerMoveThresholdForChunkUpdate;
	const float colliderGenerationDistanceThreshold = 5;

	
	public int collisionLODMesh;
	public LODInfo[] detailLevelsEather;
	public LODInfo[] detailLevelsWater;
	public static float maxViewDstEather;
	public static float maxViewDstWater;

	public Transform viewer;
	public bool useEatherMaterial;
	public Material mapMaterial;
	public Material eatherMaterial;
   public Material waterMaterial;

	public static Vector2 viewerPositionEather;
	public static Vector2 viewerPositionWater;
	Vector2 viewerPositionWaterOld;
	Vector2 viewerPositionOldEather;

	static MapGenerator mapGenerator;
	int chunkSize;
	int chunksVisibleInViewDstEather;
	int chunksVisibleInViewDstWater;

	Dictionary<Vector2, TerrainChunk> terrainChunkDictionary = new Dictionary<Vector2, TerrainChunk>();
	Dictionary<Vector2, WaterChunck> waterChunckDictionary = new Dictionary<Vector2, WaterChunck>();

	static List<TerrainChunk> visibleTerrainChunks = new List<TerrainChunk>();
	static List<WaterChunck> visibleWaterChunks = new List<WaterChunck>();

	public Transform water;
	public Transform terra;

	void Start() {

		mapGenerator = FindObjectOfType<MapGenerator> ();

		maxViewDstEather = detailLevelsEather [detailLevelsEather.Length - 1].visibleDstThreshold;
		maxViewDstWater = detailLevelsWater [detailLevelsWater.Length - 1].visibleDstThreshold;

		chunkSize = mapGenerator.mapChunkSize - 1;
		
		chunksVisibleInViewDstEather = Mathf.RoundToInt(maxViewDstEather / chunkSize);
		chunksVisibleInViewDstWater = Mathf.RoundToInt(maxViewDstWater / chunkSize);

		UpdateVisibleChunks ();
	}

	void Update() {
		viewerPositionEather = new Vector2 (viewer.position.x, viewer.position.z) / mapGenerator.terrainData.uniformScale;
		viewerPositionWater = new Vector2 (viewer.position.x, viewer.position.z);

		if(viewerPositionEather != viewerPositionOldEather){
			foreach (TerrainChunk chunk in visibleTerrainChunks)
			{
				chunk.UpdateCollisionMesh();
			}
		}

		if ((viewerPositionOldEather - viewerPositionEather).sqrMagnitude > sqrViewerMoveThresholdForChunkUpdate) {
			viewerPositionOldEather = viewerPositionEather;
			UpdateVisibleChunks ();
		}

		if ((viewerPositionWaterOld - viewerPositionWater).sqrMagnitude > sqrViewerMoveThresholdForChunkUpdate) {
			viewerPositionWaterOld = viewerPositionWater;
			UpdateVisibleChunks ();
		}

	}
		
	void UpdateVisibleChunks() {

		HashSet<Vector2> alreadyUpdatedChunkCoordsEater = new HashSet<Vector2>();
		HashSet<Vector2> alreadyUpdatedChunkCoordsWater = new HashSet<Vector2>();

		for (int i = visibleTerrainChunks.Count - 1; i >= 0; i--) {
			alreadyUpdatedChunkCoordsEater.Add(visibleTerrainChunks[i].coord);
			visibleTerrainChunks [i].UpdateTerrainChunk();
		} 
		
		for (int i = visibleWaterChunks.Count - 1; i >= 0; i--) {
			alreadyUpdatedChunkCoordsWater.Add(visibleWaterChunks[i].coord);
			visibleWaterChunks [i].UpdateWaterChunk();
		}
			
		int currentChunkCoordEatherX = Mathf.RoundToInt (viewerPositionEather.x / chunkSize);
		int currentChunkCoordEatherY = Mathf.RoundToInt (viewerPositionEather.y / chunkSize);

		for (int yOffset = -chunksVisibleInViewDstEather; yOffset <= chunksVisibleInViewDstEather; yOffset++) {
			for (int xOffset = -chunksVisibleInViewDstEather; xOffset <= chunksVisibleInViewDstEather; xOffset++) {
				Vector2 viewedChunkCoord = new Vector2 (currentChunkCoordEatherX + xOffset, currentChunkCoordEatherY + yOffset);

				if(!alreadyUpdatedChunkCoordsEater.Contains(viewedChunkCoord)){
					if (terrainChunkDictionary.ContainsKey (viewedChunkCoord)) {
						terrainChunkDictionary [viewedChunkCoord].UpdateTerrainChunk ();
					} else {
						terrainChunkDictionary.Add (viewedChunkCoord, new TerrainChunk (viewedChunkCoord, chunkSize, detailLevelsEather,collisionLODMesh, terra,useEatherMaterial,mapMaterial,eatherMaterial));
					}
				}
				
			}
		}

		int currentChunkCoordWaterX = Mathf.RoundToInt (viewerPositionWater.x / chunkSize);
		int currentChunkCoordWaterY = Mathf.RoundToInt (viewerPositionWater.y / chunkSize);

		for (int yOffset = -chunksVisibleInViewDstWater; yOffset <= chunksVisibleInViewDstWater; yOffset++) {
			for (int xOffset = -chunksVisibleInViewDstWater; xOffset <= chunksVisibleInViewDstWater; xOffset++) {
				Vector2 viewedChunkCoord = new Vector2 (currentChunkCoordWaterX + xOffset, currentChunkCoordWaterY + yOffset);

				if(!alreadyUpdatedChunkCoordsWater.Contains(viewedChunkCoord)){
					if (waterChunckDictionary.ContainsKey (viewedChunkCoord)) {
						waterChunckDictionary [viewedChunkCoord].UpdateWaterChunk ();
					} else {
						waterChunckDictionary.Add (viewedChunkCoord, new WaterChunck (viewedChunkCoord, chunkSize, detailLevelsWater, water, waterMaterial));
					}
				}				
			}
		}
	}

	public class WaterChunck {

		public Vector2 coord;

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

			this.coord = coord;

			this.detailLevels = detailLevels;

			pos = coord * size;
			bounds = new Bounds(pos,Vector2.one * size);
			Vector3 positionV3 = new Vector3(pos.x,parent.position.y,pos.y);		

			meshObj = new GameObject("Water Chunk");
			meshRenderer = meshObj.AddComponent<MeshRenderer>();
			meshFilter = meshObj.AddComponent<MeshFilter>();
			meshRenderer.material = material;
			meshObj.transform.parent = parent;
			meshObj.transform.position = positionV3;
			meshObj.transform.localScale = Vector3.one;				
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;

			SetVisible(false);

			lODMeshes = new LODMesh[detailLevels.Length];
			for (int i = 0; i < detailLevels.Length; i++) {
				lODMeshes[i] = new LODMesh(detailLevels[i].lod, true);
				lODMeshes[i].updateCallback += UpdateWaterChunk;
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

			UpdateWaterChunk ();
		}

		public void UpdateWaterChunk() {
			if (mapDataReceived) {
				float viewerDstFromNearestEdge = Mathf.Sqrt (bounds.SqrDistance (viewerPositionWater));

				bool wasVisible = IsVisible();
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

				}
				
				if(wasVisible != visible){
					if(visible){
						visibleWaterChunks.Add(this);
					}else{
						visibleWaterChunks.Remove(this);
					}
					SetVisible (visible);
				}
			}
		}

	}

	public class TerrainChunk {

		public Vector2 coord;

		GameObject meshObject;
		Vector2 position;
		Bounds bounds;

		MeshRenderer meshRenderer;
		MeshFilter meshFilter;
		MeshCollider meshCollider;

		LODInfo[] detailLevels;
		LODMesh[] lodMeshes;
		int collisionLODindex;

		MapData mapData;
		bool mapDataReceived;
		int previousLODIndex = -1;
		bool hesSetCollider;

		public TerrainChunk(Vector2 coord, int size, LODInfo[] detailLevels,int colliderLODindex, Transform parent,bool useEatherMaterial, Material material, Material eatherMaterial) {

			this.coord = coord;

			this.detailLevels = detailLevels;
			this.collisionLODindex = colliderLODindex;

			position = coord * size;
			bounds = new Bounds(position,Vector2.one * size);
			Vector3 positionV3 = new Vector3(position.x,parent.position.y,position.y);		

			meshObject = new GameObject("Terrain Chunk");
			meshRenderer = meshObject.AddComponent<MeshRenderer>();
			meshFilter = meshObject.AddComponent<MeshFilter>();
			meshCollider = meshObject.AddComponent<MeshCollider>();
			meshRenderer.material = (useEatherMaterial)? eatherMaterial : material;
			meshObject.transform.parent = parent;
			meshObject.transform.position = positionV3 * mapGenerator.terrainData.uniformScale;
			meshObject.transform.localScale = Vector3.one * mapGenerator.terrainData.uniformScale;				

			SetVisible(false);

			lodMeshes = new LODMesh[detailLevels.Length];
			for (int i = 0; i < detailLevels.Length; i++) {
				lodMeshes[i] = new LODMesh(detailLevels[i].lod,false);
				lodMeshes[i].updateCallback += UpdateTerrainChunk;
				if(i == colliderLODindex){
					lodMeshes[i].updateCallback += UpdateCollisionMesh;
				}
			}

			mapGenerator.RequestMapData(position,OnMapDataReceived);
		}

		void OnMapDataReceived(MapData mapData) {
			this.mapData = mapData;
			mapDataReceived = true;

			UpdateTerrainChunk ();
		}

		public void UpdateTerrainChunk() {
			if (mapDataReceived) {
				float viewerDstFromNearestEdge = Mathf.Sqrt (bounds.SqrDistance (viewerPositionEather));

				bool wasVisible = IsVisible();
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

				}

				if(wasVisible != visible){
					if(visible){
						visibleTerrainChunks.Add(this);
					}else{
						visibleTerrainChunks.Remove(this);
					}
					SetVisible (visible);
				}
			}
		}

		public void UpdateCollisionMesh(){
			if(!hesSetCollider){
				float sqrDistaceFromViewerToEdge = bounds.SqrDistance(viewerPositionEather);
				
				if(sqrDistaceFromViewerToEdge < detailLevels[collisionLODindex].sqrVisibleDstThreshold){
					if(!lodMeshes[collisionLODindex].hasRequestedMesh){
						lodMeshes[collisionLODindex].RequestMesh(mapData);
					}
				}

				if(sqrDistaceFromViewerToEdge < colliderGenerationDistanceThreshold * colliderGenerationDistanceThreshold){
					if(lodMeshes[collisionLODindex].hasMesh){
						meshCollider.sharedMesh = lodMeshes[collisionLODindex].mesh;
						hesSetCollider = true;
					}
				}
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
		public event System.Action updateCallback;
		bool waterChunck;

		public LODMesh(int lod, bool waterChunck) {
			this.lod = lod;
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
		[Range(0,MeshGenerator.numSupportedLODs-1)]
		public int lod;
		public float visibleDstThreshold;

		public float sqrVisibleDstThreshold{
			get{
				return visibleDstThreshold * visibleDstThreshold;
			}
		}

	}

}