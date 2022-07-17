using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class EndLessGenerator : MonoBehaviour
{	
   const float viewerMoveThresholdForChunkUpdate = 25f;
	const float sqrViewerMoveThresholdForChunkUpdate = viewerMoveThresholdForChunkUpdate * viewerMoveThresholdForChunkUpdate;
	
	public int collisionLODMesh;
	public LODInfo[] detailLevelsEather;
	public LODInfo[] detailLevelsWater;

	public MeshSettings meshSettings;
	public HeightMapSettings heightMapSettings;

	public Transform viewer;
	public Material eatherMaterial;
   public Material waterMaterial;

	Vector2 viewerPositionEather;
	Vector2 viewerPositionWater;
	Vector2 viewerPositionWaterOld;
	Vector2 viewerPositionOldEather;

	float meshWorldSizeEather;
	float meshWorldSizeWater;
	int chunksVisibleInViewDstEather;
	int chunksVisibleInViewDstWater;

	Dictionary<Vector2, TerrainChunk> terrainChunkDictionary = new Dictionary<Vector2, TerrainChunk>();
	Dictionary<Vector2, WaterChunck> waterChunckDictionary = new Dictionary<Vector2, WaterChunck>();

	List<TerrainChunk> visibleTerrainChunks = new List<TerrainChunk>();
	List<WaterChunck> visibleWaterChunks = new List<WaterChunck>();

	public Transform water;
	public Transform terra;

	void Start() {

		float maxViewDstEather = detailLevelsEather [detailLevelsEather.Length - 1].visibleDstThreshold;
		float maxViewDstWater = detailLevelsWater [detailLevelsWater.Length - 1].visibleDstThreshold;

		meshWorldSizeEather = meshSettings.meshWorldSideEather;
		meshWorldSizeWater = meshSettings.meshWorldSideWater;
		
		chunksVisibleInViewDstEather = Mathf.RoundToInt(maxViewDstEather / meshWorldSizeEather);
		chunksVisibleInViewDstWater = Mathf.RoundToInt(maxViewDstWater / meshWorldSizeWater);
		
		UpdateVisibleChunksEather ();
		UpdateVisibleChunksWater ();
	}

	void Update() {
		viewerPositionEather = new Vector2 (viewer.position.x, viewer.position.z);
		viewerPositionWater = new Vector2 (viewer.position.x, viewer.position.z);

		if(viewerPositionEather != viewerPositionOldEather){
			foreach (TerrainChunk chunk in visibleTerrainChunks)
			{
				chunk.UpdateCollisionMesh();
			}
		}

		if ((viewerPositionOldEather - viewerPositionEather).sqrMagnitude > sqrViewerMoveThresholdForChunkUpdate) {
			viewerPositionOldEather = viewerPositionEather;
			UpdateVisibleChunksEather ();
		}

		if ((viewerPositionWaterOld - viewerPositionWater).sqrMagnitude > sqrViewerMoveThresholdForChunkUpdate) {
			viewerPositionWaterOld = viewerPositionWater;
			UpdateVisibleChunksWater ();
		}

	}

	void UpdateVisibleChunksEather(){

		HashSet<Vector2> alreadyUpdatedChunkCoordsEater = new HashSet<Vector2>();

		for (int i = visibleTerrainChunks.Count - 1; i >= 0; i--) {
			alreadyUpdatedChunkCoordsEater.Add(visibleTerrainChunks[i].coord);
			visibleTerrainChunks [i].UpdateTerrainChunk();
		} 
			
		int currentChunkCoordEatherX = Mathf.RoundToInt (viewerPositionEather.x / meshWorldSizeEather);
		int currentChunkCoordEatherY = Mathf.RoundToInt (viewerPositionEather.y / meshWorldSizeEather);

		for (int yOffset = -chunksVisibleInViewDstEather; yOffset <= chunksVisibleInViewDstEather; yOffset++) {
			for (int xOffset = -chunksVisibleInViewDstEather; xOffset <= chunksVisibleInViewDstEather; xOffset++) {
				Vector2 viewedChunkCoord = new Vector2 (currentChunkCoordEatherX + xOffset, currentChunkCoordEatherY + yOffset);

				if(!alreadyUpdatedChunkCoordsEater.Contains(viewedChunkCoord)){
					if (terrainChunkDictionary.ContainsKey (viewedChunkCoord)) {
						terrainChunkDictionary [viewedChunkCoord].UpdateTerrainChunk ();
					} else {
						TerrainChunk newChunk = new TerrainChunk (viewedChunkCoord,heightMapSettings,meshSettings, detailLevelsEather,collisionLODMesh,viewer, terra,eatherMaterial);
						terrainChunkDictionary.Add (viewedChunkCoord,newChunk);
						newChunk.OnVisibilityChanged += OnTerrainChunkVisibilityChanged;
						newChunk.Load();
					}
				}
				
			}
		}
	}

	void UpdateVisibleChunksWater(){
		HashSet<Vector2> alreadyUpdatedChunkCoordsWater = new HashSet<Vector2>();

		for (int i = visibleWaterChunks.Count - 1; i >= 0; i--) {
			alreadyUpdatedChunkCoordsWater.Add(visibleWaterChunks[i].coord);
			visibleWaterChunks [i].UpdateWaterChunk();
		}

		int currentChunkCoordWaterX = Mathf.RoundToInt (viewerPositionWater.x / meshWorldSizeWater);
		int currentChunkCoordWaterY = Mathf.RoundToInt (viewerPositionWater.y / meshWorldSizeWater);

		for (int yOffset = -chunksVisibleInViewDstWater; yOffset <= chunksVisibleInViewDstWater; yOffset++) {
			for (int xOffset = -chunksVisibleInViewDstWater; xOffset <= chunksVisibleInViewDstWater; xOffset++) {
				Vector2 viewedChunkCoord = new Vector2 (currentChunkCoordWaterX + xOffset, currentChunkCoordWaterY + yOffset);

				if(!alreadyUpdatedChunkCoordsWater.Contains(viewedChunkCoord)){
					if (waterChunckDictionary.ContainsKey (viewedChunkCoord)) {
						waterChunckDictionary [viewedChunkCoord].UpdateWaterChunk ();
					} else {
						WaterChunck newChunk = new WaterChunck (viewedChunkCoord,heightMapSettings,meshSettings, detailLevelsWater,viewer, water,waterMaterial);
						waterChunckDictionary.Add (viewedChunkCoord,newChunk);
						newChunk.OnVisibilityChanged += OnWaterChunkVisibilityChanged;
						newChunk.Load();						
					}
				}				
			}
		}
	}

	void OnTerrainChunkVisibilityChanged(TerrainChunk chunk, bool IsVisible){
		if(IsVisible){
			visibleTerrainChunks.Add(chunk);
		}else{
			visibleTerrainChunks.Remove(chunk);
		}
	}

	void OnWaterChunkVisibilityChanged(WaterChunck chunk, bool IsVisible){
		if(IsVisible){
			visibleWaterChunks.Add(chunk);
		}else{
			visibleWaterChunks.Remove(chunk);
		}
	}

}

[System.Serializable]
	public struct LODInfo {
	[Range(0,MeshSettings.numSupportedLODs-1)]
	public int lod;
	public float visibleDstThreshold;

	public float sqrVisibleDstThreshold{
		get{
			return visibleDstThreshold * visibleDstThreshold;
		}
	}

}
