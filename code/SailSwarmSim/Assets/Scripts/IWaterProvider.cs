using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IWaterProvider
{
    float GetWaveAngleAt(Vector3 position);

    float GetWaveStrengthAt(Vector3 position);
}
