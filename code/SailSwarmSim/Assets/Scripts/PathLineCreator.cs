using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PathLineCreator : MonoBehaviour
{
    List<Vector3> points = new List<Vector3>();
    LineRenderer lineRenderer;

    // Start is called before the first frame update
    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(DistanceToLastPoint(transform.parent.position) > 5f)
        {
            points.Add(transform.parent.position);

            lineRenderer.positionCount = points.Count;
            lineRenderer.SetPositions(points.ToArray());
        }
    }

    private float DistanceToLastPoint(Vector3 point)
    {
        if(!points.Any()) return Mathf.Infinity;
        return Vector3.Distance(points.Last(), point);
    }

    public void SetLineColor(int groupkey) // The color of the line correlates with the color of the group in which the boat, that the line is attached to, is inside of  
    {
        string path = "LineMaterials/group" + groupkey;
        lineRenderer.GetComponent<Renderer>().material = Resources.Load(path) as Material;
    }
}
