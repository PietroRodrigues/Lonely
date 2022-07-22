using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()]
public class MeshSettings : UpdateData
{

    public const int numSupportedLODs = 5;
    public const int numSupportedChunkSize = 9;
    public const int numSupportedFlatShadedChunkSizes = 3;
    public static readonly int[] supportedChunkSizes = {48, 72, 96, 120, 144, 168, 192, 216, 240};
    public static readonly int[] supportedFlatshadedChunkSizes = {48, 72, 96};

    public float meshScaleEather = 2.5f;
    public float meshScaleWater = 2.5f;

    [Range(0,numSupportedChunkSize-1)]
	public int chunkSizeIndex;
	[Range(0,numSupportedFlatShadedChunkSizes-1)]
	public int flatShadedChunkSizeIndex;

    
    //num verts por linha de malha renderizada em LOD = 0. Inclui os 2 verts extras que são excluídos da malha final, mas usados ​​para calcular normais
    public int numVertsPerLineEather {
		get {

			return supportedChunkSizes[chunkSizeIndex] + 5;
			
		}
	}

    public int numVertsPerLineWater {
		get {

			return supportedChunkSizes[chunkSizeIndex] + 1;
			
		}
	}

    public float meshWorldSideEather{
        get {
            return  (numVertsPerLineEather - 3) * meshScaleEather;
        }
    }

    public float meshWorldSideWater{
        get {
            return  (numVertsPerLineWater - 3) * meshScaleWater;
        }
    }

}
