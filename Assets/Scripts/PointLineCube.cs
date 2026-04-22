using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using TMPro;
using Vector3 = UnityEngine.Vector3;

public class PointLineCube : MonoBehaviour
{
    private static readonly List<PointLineCube> allCubes = new List<PointLineCube>();
    
    [Header("Line")]
    [SerializeField] private Material lineMaterial;
    [SerializeField] private float lineWidth = 0.01f;
    
    
    [Header(("Text"))]
    [SerializeField] private float textHeightOffset = 0.30f ;
    [SerializeField] private float textScale = 0.20f;
    [SerializeField] private int decimals = 3;
    
    private PointLineCube previousCube;
    private LineRenderer lineRenderer;
    private TextMeshPro distanceText;
    private Camera arCamera;
    
    public void Start()
    {
        arCamera = Camera.main;
        RegisterCube();
    }

    public void Update()
    {
        if(previousCube == null || lineRenderer == null || distanceText == null)
            return;
        
        Vector3 pointA = previousCube.transform.position;
        Vector3 pointB = transform.position;
        
        lineRenderer.SetPosition(0, pointA);
        lineRenderer.SetPosition(1, pointB);
        
        float distance = Vector3.Distance(pointA, pointB);
        Vector3 middlePoint = (pointA + pointB) / 2f;
        distanceText.transform.position = middlePoint + Vector3.up * textHeightOffset;
        distanceText.text = distance.ToString("F" + decimals) + " m";

        if (arCamera != null)
        {
            Vector3 directionToCamera = arCamera.transform.position - distanceText.transform.position; 
            distanceText.transform.forward = directionToCamera.normalized;
        }
    }

    private void RegisterCube()
    {
        if (allCubes.Count > 0)
        {
            previousCube = allCubes[allCubes.Count - 1];
            CreateLineAndText();
        }
        allCubes.Add(this);
    }

    private void CreateLineAndText()
    {
        GameObject lineObject = new GameObject("Line_" + name);
        lineRenderer = lineObject.AddComponent<LineRenderer>();

        lineRenderer.positionCount = 2;
        lineRenderer.useWorldSpace = true;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.numCapVertices = 8;

        if (lineMaterial != null)
        {
            lineRenderer.material = lineMaterial;
        }
        
        
        GameObject textObject = new GameObject("DistanceText_" + name);
        distanceText = textObject.AddComponent<TextMeshPro>();
        
        distanceText.alignment = TextAlignmentOptions.Center;
        distanceText.fontSize = 2f;
        distanceText.text = "0 m";
        distanceText.transform.localScale = Vector3.one * textScale;

        
    }

    private void OnDestroy()
    {
        allCubes.Remove(this);
        if(lineRenderer != null)
            Destroy(lineRenderer);
        if (distanceText != null)
            Destroy(distanceText);
    }
}
