using UnityEngine;

[CreateAssetMenu(menuName = "Procedural/Noise/Placement Data")]
public class FastNoisePlacementData : ScriptableObject
{
    [Header("Offset Variables")]

    [SerializeField] private int offsetSeed = 4096;
    public int OffsetSeed { get { return offsetSeed; } }

    [SerializeField] private Vector3 offset = Vector3.zero;
    public Vector3 Offset { get { return offset; } }

    [SerializeField] private float offsetScale = 1f;
    public float OffsetScale { get { return offsetScale; } }

    [SerializeField] private float offsetFrequency = 1f;
    public float OffsetFrequency { get { return offsetFrequency; } }

    [Header("Fast Noise Structure")]

    [SerializeField] private int noiseSeed = 65536;
    public int NoiseSeed { get { return noiseSeed; } }

    [SerializeField] private float noiseFrequency = 1f;
    public float NoiseFrequency { get { return noiseFrequency; } }

    [SerializeField] private FastNoiseLite.NoiseType noiseType = FastNoiseLite.NoiseType.OpenSimplex2;
    public FastNoiseLite.NoiseType NoiseType { get { return noiseType; } }

    [SerializeField] private FastNoiseLite.RotationType3D rotationType = FastNoiseLite.RotationType3D.None;
    public FastNoiseLite.RotationType3D RotationType { get { return rotationType; } }

    [SerializeField] private FastNoiseLite.FractalType fractalType = FastNoiseLite.FractalType.None;
    public FastNoiseLite.FractalType FractalType { get { return fractalType; } }

    [SerializeField] private FastNoiseLite.CellularDistanceFunction distanceFunction = FastNoiseLite.CellularDistanceFunction.Euclidean;
    public FastNoiseLite.CellularDistanceFunction DistanceFunction { get { return distanceFunction; } }

    [SerializeField] private FastNoiseLite.CellularReturnType returnType = FastNoiseLite.CellularReturnType.CellValue;
    public FastNoiseLite.CellularReturnType ReturnType { get { return returnType; } }

    [SerializeField] private FastNoiseLite.DomainWarpType domainType = FastNoiseLite.DomainWarpType.OpenSimplex2;
    public FastNoiseLite.DomainWarpType DomainType { get { return domainType; } }

    [Header("Fractal Noise Settings")]
    
    [ConditionalHide("fractalType", FastNoiseLite.FractalType.None, true)]
    [Range(1, 12)] [SerializeField] private int noiseOctaves = 3;
    public int NoiseOctaves { get { return noiseOctaves; } }

    
    [ConditionalHide("fractalType", FastNoiseLite.FractalType.None, true)]
    [Range(1.001f, 5f)] [SerializeField] private float lacunarity = 2f;
    public float Lacunarity { get { return lacunarity; } }

    [ConditionalHide("fractalType", FastNoiseLite.FractalType.None, true)]
    [SerializeField] private float gain = 0.5f;
    public float Gain { get { return gain; } }
    
    [ConditionalHide("fractalType", FastNoiseLite.FractalType.None, true)]
    [Range(0f, 1f)] [SerializeField] private float weight = 1f;
    public float Weight { get { return weight; } }
    
    [ConditionalHide("fractalType", FastNoiseLite.FractalType.PingPong)]
    [SerializeField] private float pingPong = 2f;
    public float PingPong { get { return pingPong; } }

    [ConditionalHide("fractalType", FastNoiseLite.FractalType.None, true)]
    [Range(0f, 1f)] [SerializeField] private float jitter = 1f;
    public float Jitter { get { return jitter; } }

    [ConditionalHide("fractalType", FastNoiseLite.FractalType.None, true)]
    [SerializeField] private float domainWarpAmplitude = 1f;
    public float DomainWarpAmplitude { get { return domainWarpAmplitude; } }
}