using UnityEngine;
using UnityEditor;

public class ProceduralSphereMeshCreator : ScriptableWizard
{
    [MenuItem("Assets/Create/Procedural Sphere Mesh")]
    private static void CreateWizard()
    {
        DisplayWizard<ProceduralSphereMeshCreator>("Create Procedural Sphere Mesh");
    }

    [Header("Generate Options")]
    [SerializeField] private bool generateUVs = false;
    [SerializeField] private ProceduralSphereObject.GenerateNormalsType generateNormalsType = ProceduralSphereObject.GenerateNormalsType.GenerateNormalsFromMesh;

    [Header("Randomization Options")]
    [SerializeField] private bool randomizeNoiseSeed = false;

    [Header("Mesh Output Variables")]
    [Range(0, 6)]
    [SerializeField] private int subdivisions = 4;
    [SerializeField] private float radius = 8f;
    [SerializeField] private bool normalizeNoiseOutput = true;
    [SerializeField] private float noiseOutputMultiplier = 1f;

    [Header("Mesh Noise Data")]
    [SerializeField] private FastNoiseMeshData fnMeshData = null;

    private void OnWizardCreate()
    {
        string path = EditorUtility.SaveFilePanelInProject
            (
            "Save Mesh",
            "Procedural Sphere",
            "asset",
            "Specify where to save the mesh"
            );

        if(path.Length > 0)
        {
            if (fnMeshData != null)
            {
                int seed = fnMeshData.NoiseSeed;

                if (randomizeNoiseSeed)
                {
                    seed = Random.Range(-int.MaxValue, int.MaxValue);
                }

                Noise.FastNoiseData fnData = new Noise.FastNoiseData(seed, fnMeshData.NoiseFrequency, fnMeshData.NoiseType, fnMeshData.RotationType, fnMeshData.FractalType,
                                                                        fnMeshData.DistanceFunction, fnMeshData.ReturnType, fnMeshData.DomainType, fnMeshData.NoiseOctaves, fnMeshData.Lacunarity,
                                                                        fnMeshData.Gain, fnMeshData.Weight, fnMeshData.PingPong, fnMeshData.Jitter, fnMeshData.DomainWarpAmplitude);

                Mesh mesh = SphereGenerator.CreateSphere(subdivisions, radius, normalizeNoiseOutput, generateNormalsType, noiseOutputMultiplier, fnData, fnMeshData.OffsetSeed, fnMeshData.Offset, fnMeshData.OffsetScale, fnMeshData.OffsetFrequency, generateUVs);
                AssetDatabase.CreateAsset(mesh, path);
                Selection.activeObject = mesh;
            }
            else
            {
                Debug.Log("NO FAST NOISE MESH DATA ASSIGNED");
            }
        }
    }
}