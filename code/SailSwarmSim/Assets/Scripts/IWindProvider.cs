using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IWindProvider
{
    float GetWindAngleAt(Vector3 position);

    float GetWindSpeedAt(Vector3 position);
}
