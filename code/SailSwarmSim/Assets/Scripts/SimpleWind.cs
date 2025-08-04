using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleWind : MonoBehaviour, IWindProvider
{
    [Range(0, 360)]public float windRotation;
    public GameObject arrow;
    [Range( 1, 50)]public float windStrength;

    public float GetWindAngleAt(Vector3 position)
    {
        return windRotation;
    }

    public float GetWindSpeedAt(Vector3 position)
    {
        return windStrength;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 vectorPresentation = Quaternion.Euler(0, windRotation, 0) * new Vector3(0, 0, 1);
    }

}
