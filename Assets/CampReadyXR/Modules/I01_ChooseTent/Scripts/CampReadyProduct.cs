using System;
using UnityEngine;

[CreateAssetMenu(menuName = "CampReady/Product", fileName = "CampReadyProduct")]
public sealed class CampReadyProduct : ScriptableObject
{
    [Serializable]
    public sealed class Colorway
    {
        public string id, label;
        public Color swatch = Color.white;
        public int referencePalette;
        public Material[] materials;
    }

    [Serializable]
    public sealed class Specification
    {
        public string label, value;
    }

    [Serializable]
    public sealed class LessonPart
    {
        public string id, label, connectorType;
        public GameObject prefab;
        public Mesh mesh;
        public Material material;
        public Vector3 position, angles, socketTip;
        public Vector3 colliderCenter, colliderSize;
    }

    [Serializable]
    public sealed class Connection
    {
        public Mesh connectorMesh;
        public Material connectorMaterial;
        public string acceptedType, partLabel, connectorLabel;
        public Vector3 position;
        public Vector3 outward = Vector3.left;
        [Min(.005f)] public float positionTolerance = .045f;
        [Range(1,45)] public float angularTolerance = 13f;
        [Min(.04f)] public float approachDistance = .20f;
    }

    public string id, displayName;
    public Sprite thumbnail;
    public CampReadyModel modelPrefab;
    public string sceneModelId;
    public Colorway[] colorways = Array.Empty<Colorway>();
    public string defaultColor;
    public Specification[] specifications = Array.Empty<Specification>();
    public Vector3 modelMetres, groundOffset, outsideEye, insideEye;
    public Mesh interiorBoundary;
    [Min(.01f)] public float boundaryDistance = .075f;
    [Min(.001f)] public float boundaryHysteresis = .015f;
    public LessonPart[] parts = Array.Empty<LessonPart>();
    public Connection connection;
    public bool productReady, campingReady, interiorReady, componentsReady, assemblyReady;

    public Colorway FindColor(string colorId)
    {
        foreach (var color in colorways)
            if (color.id == colorId) return color;
        return Array.Find(colorways, color => color.id == defaultColor) ??
            (colorways.Length == 0 ? null : colorways[0]);
    }

    public bool HasModel => modelPrefab != null || !string.IsNullOrEmpty(sceneModelId);
}
