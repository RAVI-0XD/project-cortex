using UnityEngine;

public static class Noise
{
    public struct FastNoiseData
    {
        public int seed;
        public float frequency;
        public FastNoiseLite.NoiseType noiseType;
        public FastNoiseLite.RotationType3D rotationType;
        public FastNoiseLite.FractalType fractal;
        public FastNoiseLite.CellularDistanceFunction cellularDistance;
        public FastNoiseLite.CellularReturnType cellularReturn;
        public FastNoiseLite.DomainWarpType domain;
        public int octaves;
        public float lacunarity;
        public float gain;
        public float weight;
        public float pingPong;
        public float jitter;
        public float domainWarpAmplitude;

        public FastNoiseData(   int seed, float frequency, FastNoiseLite.NoiseType noiseType, FastNoiseLite.RotationType3D rotationType,
                                FastNoiseLite.FractalType fractal, FastNoiseLite.CellularDistanceFunction cellularDistance,
                                FastNoiseLite.CellularReturnType cellularReturn, FastNoiseLite.DomainWarpType domain,
                                int octaves, float lacunarity, float gain, float weight, float pingPong, float jitter, float domainWarpAmplitude)
        {
            this.seed = seed;
            this.frequency = frequency;
            this.noiseType = noiseType;
            this.rotationType = rotationType;
            this.fractal = fractal;
            this.cellularDistance = cellularDistance;
            this.cellularReturn = cellularReturn;
            this.domain = domain;
            this.octaves = octaves;
            this.lacunarity = lacunarity;
            this.gain = gain;
            this.weight = weight;
            this.pingPong = pingPong;
            this.jitter = jitter;
            this.domainWarpAmplitude = domainWarpAmplitude;
        }
    }

    public static float GenerateFastNoise(  Vector3 vertex, bool normalize, FastNoiseData fnData, int offsetSeed, Vector3 offset, float offsetScale, float offsetFreq)
    {
        System.Random prng = new System.Random(offsetSeed);

        float offsetX = prng.Next(-100000, 100000) + offset.x;
        float offsetY = prng.Next(-100000, 100000) + offset.y;
        float offsetZ = prng.Next(-100000, 100000) + offset.z;

        if (offsetScale <= 0f)
        {
            offsetScale = Mathf.Epsilon;
        }

        if (offsetFreq <= 0f)
        {
            offsetScale = Mathf.Epsilon;
        }

        float sampleX = vertex.x / offsetScale * offsetFreq + offsetX;
        float sampleY = vertex.y / offsetScale * offsetFreq + offsetY;
        float sampleZ = vertex.z / offsetScale * offsetFreq + offsetZ;

        FastNoiseLite noise = new FastNoiseLite();

        noise.SetSeed(fnData.seed);
        noise.SetFrequency(fnData.frequency);
        noise.SetNoiseType(fnData.noiseType);
        noise.SetRotationType3D(fnData.rotationType);
        noise.SetFractalType(fnData.fractal);
        noise.SetCellularDistanceFunction(fnData.cellularDistance);
        noise.SetCellularReturnType(fnData.cellularReturn);
        noise.SetDomainWarpType(fnData.domain);
        noise.SetFractalOctaves(fnData.octaves);
        noise.SetFractalLacunarity(fnData.lacunarity);
        noise.SetFractalGain(fnData.gain);
        noise.SetFractalWeightedStrength(fnData.weight);
        noise.SetFractalPingPongStrength(fnData.pingPong);
        noise.SetCellularJitter(fnData.jitter);
        noise.SetDomainWarpAmp(fnData.domainWarpAmplitude);

        float nValue = noise.GetNoise(sampleX, sampleY, sampleZ);

        if(normalize)
        {
            nValue += 1f;
            nValue *= 0.5f;
        }

        return nValue;
    }
}