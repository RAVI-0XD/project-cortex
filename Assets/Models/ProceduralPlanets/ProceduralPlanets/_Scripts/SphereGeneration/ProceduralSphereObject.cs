using System.Collections;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ProceduralSphereObject : MonoBehaviour
{
    [Header("Generate Options")]
    [SerializeField] private bool generateOnStart = false;
    [SerializeField] private bool generateUVs = false;
    public enum GenerateNormalsType { GenerateNormalsFromMesh, UnityCalculateNormals }
    [SerializeField] private GenerateNormalsType generateNormalsType = GenerateNormalsType.GenerateNormalsFromMesh;
    [SerializeField] private bool generatePlaceableObjects = false;
    [SerializeField] private bool generateLiquidAndClouds = false;

    [Header("Assign Collider")]
    [SerializeField] private MeshCollider mColl = null;    

    [Header("Placeable Objects Settings")]
    [SerializeField] private Transform placeableObjectsParent = null;
    [SerializeField] private PlaceableObject[] placeableObjects = null;
    [Range(-1f, 1f)]
    [SerializeField] private float minPlaceHeight = -1f;
    [Range(64, 4096)] [SerializeField] private int placeableObjectYieldNumber = 128;

    [Header("Surface Liquid Settings")]

    [ConditionalHide("generateLiquidAndClouds", true)]
    [SerializeField] private Transform surfaceLiquidParent = null;
    [ConditionalHide("generateLiquidAndClouds", true)]
    [SerializeField] private GameObject surfaceLiquidPrefab = null;
    [ConditionalHide("generateLiquidAndClouds", true)]
    [SerializeField] private float surfaceLiquidScaleMultiplier = 1f;
    [ConditionalHide("generateLiquidAndClouds", true)]
    [SerializeField] private bool randomizeSeedSurfaceLiquidLikelihood = false;
    [ConditionalHide("generateLiquidAndClouds", true)]
    [Range(0f, 100f)] [SerializeField] private float surfaceLiquidLikelyhoodPercentage = 50f;
    [ConditionalHide("generateLiquidAndClouds", true)]
    [SerializeField] private bool randomizeSurfaceLiquidHeight = false;
    [ConditionalHide("generateLiquidAndClouds", true)]
    [Range(-1f, 1f)] [SerializeField] private float surfaceLiquidHeight = 0f;

    [Header("Clouds Settings")]

    [ConditionalHide("generateLiquidAndClouds", true)]
    [SerializeField] private Transform cloudsParent = null;
    [ConditionalHide("generateLiquidAndClouds", true)]
    [SerializeField] private GameObject cloudsPrefab = null;
    [ConditionalHide("generateLiquidAndClouds", true)]
    [SerializeField] private float cloudsScaleMultiplier = 1f;
    [ConditionalHide("generateLiquidAndClouds", true)]
    [SerializeField] private bool randomizeSeedCloudsLikelihood = false;
    [ConditionalHide("generateLiquidAndClouds", true)]
    [Range(0f, 100f)] [SerializeField] private float cloudsLikelyhoodPercentage = 50f;
    [ConditionalHide("generateLiquidAndClouds", true)]
    [SerializeField] private bool randomizeCloudsHeight = false;
    [ConditionalHide("generateLiquidAndClouds", true)]
    [Range(1f, 8f)] [SerializeField] private float cloudsHeight = 2.23f;

    [Header("Randomization Options")]
    [SerializeField] private bool randomizeNoiseSeed = false;
    [SerializeField] private bool randomizePlaceableObjectsSeed = false;

    [Header("Mesh Output Variables")]
    [Range(0, 6)]
    [SerializeField] private int subdivisions = 4;    
    [SerializeField] private float radius = 8f;
    [SerializeField] private bool normalizeNoiseOutput = true;    
    [SerializeField] private float noiseOutputMultiplier = 1f;

#region // MESH NOISE DATA

    [Header("Mesh Noise Data")]
    [SerializeField] private FastNoiseMeshData fnMeshData = null;    

#endregion

#region // PLACEABLE OBJECT NOISE DATA

    [Header("Placeable Object Noise Data")]

    [ConditionalHide("generatePlaceableObjects", true)]
    [SerializeField] private FastNoisePlacementData fnPlacementData = null;    

#endregion
    
    private MeshFilter mf;    

    private void Start()
    {
        mf = GetComponent<MeshFilter>();

        if(generateOnStart)
        {
            GenerateSphere();
        }
    }
    
    public void GenerateSphere()
    {
#if UNITY_EDITOR
        if (UnityEditor.EditorApplication.isPlaying)
        {
            if (fnMeshData != null)
            {
                StopAllCoroutines();
                StartCoroutine(CoroutineGenereateSphere());
            }
        }
        else
        {
            ClearSphere();

            if (mf == null)
            {
                mf = GetComponent<MeshFilter>();
            }

            int seed = fnMeshData.NoiseSeed;

            if (randomizeNoiseSeed)
            {
                seed = Random.Range(-int.MaxValue, int.MaxValue);
            }

            Noise.FastNoiseData fnData = new Noise.FastNoiseData(seed, fnMeshData.NoiseFrequency, fnMeshData.NoiseType, fnMeshData.RotationType, fnMeshData.FractalType,
                                                                    fnMeshData.DistanceFunction, fnMeshData.ReturnType, fnMeshData.DomainType, fnMeshData.NoiseOctaves, fnMeshData.Lacunarity,
                                                                    fnMeshData.Gain, fnMeshData.Weight, fnMeshData.PingPong, fnMeshData.Jitter, fnMeshData.DomainWarpAmplitude);
            
            mf.mesh = SphereGenerator.CreateSphere(subdivisions, radius, normalizeNoiseOutput, generateNormalsType, noiseOutputMultiplier, fnData, fnMeshData.OffsetSeed, fnMeshData.Offset, fnMeshData.OffsetScale, fnMeshData.OffsetFrequency, generateUVs);
            
            UpdateCollider();

            if (generateLiquidAndClouds)
            {
                GenerateSurfaceLiquid(seed);
                GenerateClouds(seed);
            }

            if (generatePlaceableObjects)
            {
                if (fnPlacementData != null)
                {
                    GeneratePlaceableObjects();
                }
            }            
        }
#else
        if (fnMeshData != null)
            {
                StopAllCoroutines();
                StartCoroutine(CoroutineGenereateSphere());
            }
#endif       
    }
    public void ClearSphere()
    {
#if UNITY_EDITOR
        if(UnityEditor.EditorApplication.isPlaying)
        {
            StopAllCoroutines();
            StartCoroutine(CoroutineClearSphere());
        }
        else
        {           
            if (surfaceLiquidParent != null)
            {
                while (surfaceLiquidParent.childCount > 0)
                {
                    DestroyImmediate(surfaceLiquidParent.GetChild(0).gameObject);
                }
            }

            if (cloudsParent != null)
            {
                while (cloudsParent.childCount > 0)
                {
                    DestroyImmediate(cloudsParent.GetChild(0).gameObject);
                }
            }

            if (mf == null)
            {
                mf = GetComponent<MeshFilter>();
            }

            ClearPlaceableObjects();
            ClearCollider();
            mf.mesh = null;                     
        }
#else
        StopAllCoroutines();
        StartCoroutine(CoroutineClearSphere());
#endif
    }
    public void GeneratePlaceableObjects()
    {

#if UNITY_EDITOR
        if (UnityEditor.EditorApplication.isPlaying)
        {
            if (fnPlacementData != null)
            {
                StopAllCoroutines();
                StartCoroutine(CoroutineGeneratePlaceableObjects());
            }
        }
        else
        {
            if (fnPlacementData != null)
            {
                PlaceObjects();
            }
        }
#else
        if (fnPlacementData != null)
            {
                StopAllCoroutines();
                StartCoroutine(CoroutineGeneratePlaceableObjects());
            }
#endif
    }
    public void ClearPlaceableObjects()
    {
#if UNITY_EDITOR
        if (UnityEditor.EditorApplication.isPlaying)
        {
            StopAllCoroutines();
            StartCoroutine(CoroutineClearPlaceableObjects());
        }
        else
        {
            if (placeableObjectsParent != null)
            {
                while (placeableObjectsParent.childCount > 0)
                {
                    DestroyImmediate(placeableObjectsParent.GetChild(0).gameObject);
                }
            }            
        }
#else
        StopAllCoroutines();
        StartCoroutine(CoroutineClearPlaceableObjects());
#endif

    }
    public void SetGeneratePlaceableObjectsFalse()
    {
        generatePlaceableObjects = false;
    }

    private void UpdateCollider()
    {
        if(mColl != null)
        { 
            if (mf != null)
            {
                mColl.sharedMesh = mf.sharedMesh;
            }
        }
    }
    private void ClearCollider()
    {
        if (mColl != null)
        {
            mColl.sharedMesh = null;
        }
    }    
    private void PlaceObjects()
    {
        if (placeableObjectsParent != null)
        {
            while (placeableObjectsParent.childCount > 0)
            {
                DestroyImmediate(placeableObjectsParent.GetChild(0).gameObject);
            }

            if(placeableObjects != null)
            {
                if(placeableObjects.Length > 0)
                {                   
                    if(mf == null)
                    {
                        mf = GetComponent<MeshFilter>();
                    }

                    if (mf.sharedMesh != null)
                    {
                        if (mf.sharedMesh.vertices != null)
                        {
                            Vector3[] verts = mf.sharedMesh.vertices;

                            int seed = fnPlacementData.NoiseSeed;

                            if (randomizePlaceableObjectsSeed)
                            {
                                seed = Random.Range(-int.MaxValue, int.MaxValue);
                            }

                            Noise.FastNoiseData fnData = new Noise.FastNoiseData(seed, fnPlacementData.NoiseFrequency, fnPlacementData.NoiseType, fnPlacementData.RotationType, fnPlacementData.FractalType,
                                                                            fnPlacementData.DistanceFunction, fnPlacementData.ReturnType, fnPlacementData.DomainType, fnPlacementData.NoiseOctaves, fnPlacementData.Lacunarity,
                                                                            fnPlacementData.Gain, fnPlacementData.Weight, fnPlacementData.PingPong, fnPlacementData.Jitter, fnPlacementData.DomainWarpAmplitude);
                            float h = minPlaceHeight;
                            if(normalizeNoiseOutput)
                            {
                                h = (h + 1) *0.5f;
                            }

                            h *= noiseOutputMultiplier;

                            float minHeight = radius + h;                            

                            for (int i = 0; i < verts.Length; i++)
                            {
                                Vector3 vert = verts[i];

                                float noise = Noise.GenerateFastNoise(vert, true, fnData, fnPlacementData.OffsetSeed, fnPlacementData.Offset, fnPlacementData.OffsetScale, fnPlacementData.OffsetFrequency);

                                if (vert.magnitude > minHeight)
                                {
                                    for (int j = 0; j < placeableObjects.Length; j++)
                                    {
                                        if (placeableObjects[j] != null)
                                        {
                                            if (noise < placeableObjects[j].SpawnMaximum && noise > placeableObjects[j].SpawnMinimum)
                                            {
                                                if (placeableObjects[j].Prefab != null)
                                                {
                                                    SpawnObject(placeableObjects[j], vert);
                                                }
                                            }
                                        }
                                    }
                                }
                            }                            
                        }
                    }
                }
            }
        }
    }

    private void SpawnObject(PlaceableObject pObj, Vector3 vert)
    {
        if (placeableObjectsParent != null)
        {
            Vector3 up = vert.normalized;

            Quaternion rotation;

            if (pObj.RandomRotation)
            {
                rotation = Quaternion.LookRotation(Offset(up), up);
            }
            else
            {
                rotation = Quaternion.FromToRotation(Vector3.up, up);
            }

            Vector3 sphereVert = CoordinateConversions.CartesianToSpherical(vert.x, vert.y, vert.z);
            sphereVert.x = sphereVert.x + pObj.VerticalOffset;
            Vector3 reconvert = CoordinateConversions.SphericalToCartesian(sphereVert);

            GameObject surfaceObject = Instantiate(pObj.Prefab, reconvert + transform.position, rotation, placeableObjectsParent);
        }
        else
        {
            Debug.Log("PLACEABLE OBJECT PARENT TRANSFORM NEEDS ASSIGNED");
        }
    }

    private Vector3 Offset(Vector3 direction)
    {
        Vector3 off = Vector3.zero;

        while (off == Vector3.zero)
        {
            off = GetRandomOffset(direction);
        }

        return off;
    }
    private Vector3 GetRandomOffset(Vector3 normal)
    {
        Vector3 offset = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f));

        if (offset == Vector3.zero)
        {
            offset = Vector3.right;
        }

        Vector3 off = Vector3.ProjectOnPlane(offset, normal.normalized).normalized;

        return off;
    }

    private void GenerateSurfaceLiquid(int slSeed)
    {
        if(surfaceLiquidParent != null)
        {
            while(surfaceLiquidParent.childCount > 0)
            {
                DestroyImmediate(surfaceLiquidParent.GetChild(0).gameObject);
            }

            if (surfaceLiquidPrefab != null)
            {
                float time = Time.time * 100000f;
                Random.InitState((int)time);

                float noiseValue = Random.value * 100f;
                float h = Random.Range(-1f, 1f);                

                Random.InitState(slSeed);

                float nv = Random.value * 100f;
                float hr = Random.Range(-1f, 1f);

                if (!randomizeSeedSurfaceLiquidLikelihood)
                {
                    noiseValue = nv;
                }

                if (!randomizeSurfaceLiquidHeight)
                {
                    h = hr;
                }                

                if(noiseValue <= surfaceLiquidLikelyhoodPercentage)
                {
                    if(!randomizeSurfaceLiquidHeight)
                    {                                                                                   
                        h = surfaceLiquidHeight;                        
                    }                   

                    if (normalizeNoiseOutput)
                    {
                        h = (h + 1) * 0.5f;
                    }

                    h *= noiseOutputMultiplier;
                    float scale = (radius + h) * surfaceLiquidScaleMultiplier;

                    GameObject go = Instantiate(surfaceLiquidPrefab, transform.position, Quaternion.identity, surfaceLiquidParent);
                    go.transform.localScale = new Vector3(scale, scale, scale);
                }
            }
        }        
    }
    private void GenerateClouds(int cSeed)
    {
        if(cloudsParent != null)
        {
            while (cloudsParent.childCount > 0)
            {
                DestroyImmediate(cloudsParent.GetChild(0).gameObject);
            }

            if (cloudsPrefab != null)
            {
                float time = Time.time * 100000f;
                Random.InitState((int)time);

                float noiseValue = Random.value * 100f;            
                float h = Random.Range(1f, 8f);

                Random.InitState(cSeed);

                float nv = Random.value * 100f;
                float hr = Random.Range(1f, 8f);

                if (!randomizeSeedCloudsLikelihood)
                {
                    noiseValue = nv;
                }

                if (!randomizeCloudsHeight)
                {
                    h = hr;
                }

                if (noiseValue <= cloudsLikelyhoodPercentage)
                {
                    if(!randomizeCloudsHeight)
                    {
                        h = cloudsHeight;
                    }                    
                    
                    if(normalizeNoiseOutput)
                    {
                        h = ((h - 1f) / (8f - 1f)) + 1f;
                    }

                    h *= noiseOutputMultiplier;
                    float scale = (radius + h) * cloudsScaleMultiplier;

                    GameObject go = Instantiate(cloudsPrefab, transform.position, Quaternion.identity, cloudsParent);
                    go.transform.localScale = new Vector3(scale, scale, scale);
                }
            }
        }        
    }

    private IEnumerator CoroutineGenereateSphere()
    {
        if (mf == null)
        {
            mf = GetComponent<MeshFilter>();
        }

        int seed = fnMeshData.NoiseSeed;

        if (randomizeNoiseSeed)
        {
            seed = Random.Range(-int.MaxValue, int.MaxValue);
        }

        Noise.FastNoiseData fnData = new Noise.FastNoiseData(seed, fnMeshData.NoiseFrequency, fnMeshData.NoiseType, fnMeshData.RotationType, fnMeshData.FractalType,
                                                                    fnMeshData.DistanceFunction, fnMeshData.ReturnType, fnMeshData.DomainType, fnMeshData.NoiseOctaves, fnMeshData.Lacunarity,
                                                                    fnMeshData.Gain, fnMeshData.Weight, fnMeshData.PingPong, fnMeshData.Jitter, fnMeshData.DomainWarpAmplitude);

        yield return null;

        mf.mesh = SphereGenerator.CreateSphere(subdivisions, radius, normalizeNoiseOutput, generateNormalsType, noiseOutputMultiplier, fnData, fnMeshData.OffsetSeed, fnMeshData.Offset, fnMeshData.OffsetScale, fnMeshData.OffsetFrequency, generateUVs);

        yield return null;

        UpdateCollider();

        yield return null;

        if (generatePlaceableObjects)
        {
            StartCoroutine(CoroutineGeneratePlaceableObjects());
        }

        if (generateLiquidAndClouds)
        {
            yield return null;

            GenerateSurfaceLiquid(seed);

            yield return null;

            GenerateClouds(seed);
        }
    }
    private IEnumerator CoroutineClearSphere()
    {
        if (mf == null)
        {
            mf = GetComponent<MeshFilter>();
        }

        yield return StartCoroutine(CoroutineClearPlaceableObjects());

        mf.mesh = null;

        yield return null;

        ClearCollider();

        yield return null;

        if (surfaceLiquidParent != null)
        {
            while (surfaceLiquidParent.childCount > 0)
            {              
                DestroyImmediate(surfaceLiquidParent.GetChild(0).gameObject);

                yield return null;
            }
        }

        if (cloudsParent != null)
        {
            while (cloudsParent.childCount > 0)
            {                
                DestroyImmediate(cloudsParent.GetChild(0).gameObject);
            }
        }
    }
    private IEnumerator CoroutineGeneratePlaceableObjects()
    {
        int objs = 0;

        if (placeableObjectsParent != null)
        {           
            while (placeableObjectsParent.childCount > 0)
            {
                if (objs >= placeableObjectYieldNumber)
                {
                    objs = 0;
                    yield return null;
                }

                DestroyImmediate(placeableObjectsParent.GetChild(0).gameObject);
                objs += 1;
            }
        }

        if (placeableObjects != null)
        {
            if (placeableObjects.Length > 0)
            {
                if (mf == null)
                {
                    mf = GetComponent<MeshFilter>();
                }
                if (mf.sharedMesh != null)
                {
                    if (mf.sharedMesh.vertices != null)
                    {
                        Vector3[] verts = mf.sharedMesh.vertices;

                        int seed = fnPlacementData.NoiseSeed;

                        if (randomizePlaceableObjectsSeed)
                        {
                            seed = Random.Range(-int.MaxValue, int.MaxValue);
                        }

                        Noise.FastNoiseData fnData = new Noise.FastNoiseData(seed, fnPlacementData.NoiseFrequency, fnPlacementData.NoiseType, fnPlacementData.RotationType, fnPlacementData.FractalType,
                                                                        fnPlacementData.DistanceFunction, fnPlacementData.ReturnType, fnPlacementData.DomainType, fnPlacementData.NoiseOctaves, fnPlacementData.Lacunarity,
                                                                        fnPlacementData.Gain, fnPlacementData.Weight, fnPlacementData.PingPong, fnPlacementData.Jitter, fnPlacementData.DomainWarpAmplitude);

                        float h = minPlaceHeight;
                        if (normalizeNoiseOutput)
                        {
                            h = (h + 1) * 0.5f;
                        }

                        h *= noiseOutputMultiplier;

                        float minHeight = radius + h;

                        for (int i = 0; i < verts.Length; i++)
                        {
                            if (objs >= placeableObjectYieldNumber)
                            {
                                objs = 0;
                                yield return null;
                            }
                            
                            Vector3 vert = verts[i];

                            float noise = Noise.GenerateFastNoise(vert, true, fnData, fnPlacementData.OffsetSeed, fnPlacementData.Offset, fnPlacementData.OffsetScale, fnPlacementData.OffsetFrequency);

                            if (vert.magnitude > minHeight)
                            {
                                for (int j = 0; j < placeableObjects.Length; j++)
                                {
                                    if (placeableObjects[j] != null)
                                    {
                                        if (noise < placeableObjects[j].SpawnMaximum && noise > placeableObjects[j].SpawnMinimum)
                                        {
                                            if (placeableObjects[j].Prefab != null)
                                            {
                                                SpawnObject(placeableObjects[j], vert);
                                            }
                                        }
                                    }
                                }

                                objs += 1;
                            }
                        }                                            
                    }
                }
            }
        }
    }
    private IEnumerator CoroutineClearPlaceableObjects()
    {
        int objectsDestroyed = 0;

        if (placeableObjectsParent != null)
        {          
            while (placeableObjectsParent.childCount > 0)
            {
                if(objectsDestroyed >= placeableObjectYieldNumber)
                {
                    objectsDestroyed = 0;
                    yield return null;
                }

                DestroyImmediate(placeableObjectsParent.GetChild(0).gameObject);
                objectsDestroyed += 1;
            }
        }        
    }
}