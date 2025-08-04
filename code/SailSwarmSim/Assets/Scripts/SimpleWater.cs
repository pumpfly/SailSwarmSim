using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleWater : MonoBehaviour, IWaterProvider
{
    [Range(0, 360)] public float waveAngle;
    [Range(1, 50)] public float waveStrength;

    float IWaterProvider.GetWaveAngleAt(Vector3 position)
    {
        return waveAngle;
    }

    float IWaterProvider.GetWaveStrengthAt(Vector3 position)
    {
        return waveStrength;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 vectorPresentation = Quaternion.Euler(0, waveAngle, 0) * new Vector3(0, 0, 1);
    }
}
