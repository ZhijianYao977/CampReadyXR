using System;
using System.Collections.Generic;
using CampReadyXR.Assembly;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

public static class AssemblySceneBuilder
{
    const string Root = "Assets/CampReadyXR/Modules/I02_Assembly";
    const string ModulePath = Root + "/Prefabs/AssemblyModule.prefab";
    const string ScenePath = "Assets/CampReadyXR/Modules/I02_Assembly/Scenes/I02_Assembly.unity";
    const string SleeveMeshPath = Root + "/Models/SleeveMesh.asset";

    [MenuItem("CampReady XR/Update I02 Sleeve Joint")]
    public static void UpdateSleeveJoint()
    {
        if (EditorApplication.isPlaying)
            throw new Exception("Leave Play Mode before updating I02.");
        if (AssetDatabase.LoadAssetAtPath<GameObject>(ModulePath) == null)
            throw new Exception("Existing AssemblyModule prefab is missing.");

        var root = PrefabUtility.LoadPrefabContents(ModulePath);
        try
        {
            foreach (var name in new[] { "Tent Pole A", "Tent Pole B", "Fixed Connector", "Socket A", "Socket B" })
            {
                var old = root.transform.Find(name);
                if (old != null)
                    UnityEngine.Object.DestroyImmediate(old.gameObject);
            }

            var metal = GetMaterial("Rod", new Color(.78f, .82f, .86f), .85f, .76f);
            var interior = GetMaterial("Connector", new Color(.10f, .12f, .14f), .25f, .32f);
            var green = GetMaterial("Success", new Color(.12f, .95f, .25f), .25f, .55f);
            var mesh = GetSleeveMesh();

            var rodB = NewObject("Tent Pole B (Fixed)", root.transform);
            rodB.transform.localPosition = new Vector3(.15f, 1.15f, 1.55f);
            var bBody = Cylinder("Aluminum Shaft", rodB.transform, new Vector3(.59f, 0, 0),
                .41f, .05f, metal);
            UnityEngine.Object.DestroyImmediate(bBody.GetComponent<Collider>());
            var bCollider = rodB.AddComponent<BoxCollider>();
            bCollider.center = new Vector3(.67f, 0, 0);
            bCollider.size = new Vector3(.66f, .09f, .09f);

            var sleeve = NewObject("Hollow Sleeve", rodB.transform);
            sleeve.AddComponent<MeshFilter>().sharedMesh = mesh;
            var sleeveRenderer = sleeve.AddComponent<MeshRenderer>();
            sleeveRenderer.sharedMaterial = metal;
            var darkCap = Cylinder("Recess Interior", rodB.transform, new Vector3(.18f, 0, 0),
                .002f, .0305f, interior);
            UnityEngine.Object.DestroyImmediate(darkCap.GetComponent<Collider>());

            var rodA = NewObject("Tent Pole A", root.transform);
            rodA.transform.localPosition = new Vector3(-.65f, 1.15f, .85f);
            var body = rodA.AddComponent<Rigidbody>();
            body.useGravity = false;
            body.mass = .2f;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            var aShaft = Cylinder("Aluminum Shaft", rodA.transform, Vector3.zero, .5f, .05f, metal);
            var tip = Cylinder("Insertion Tip", rodA.transform, new Vector3(.575f, 0, 0),
                .075f, .028f, metal);
            var shoulder = NewObject("Male Shoulder", rodA.transform).transform;
            shoulder.localPosition = new Vector3(.5f, 0, 0);
            var grab = rodA.AddComponent<XRGrabInteractable>();
            grab.colliders.Clear();
            grab.colliders.Add(aShaft.GetComponent<Collider>());
            grab.colliders.Add(tip.GetComponent<Collider>());

            var socketObject = NewObject("Sleeve Socket", rodB.transform);
            var trigger = socketObject.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = .22f;
            var socket = socketObject.AddComponent<SleeveSocketInteractor>();
            socket.showInteractableHoverMeshes = false;
            socket.recycleDelayTime = 0f;
            var attach = NewObject("Attach", socketObject.transform).transform;
            attach.localPosition = new Vector3(-.5f, 0, 0);
            socket.attachTransform = attach;
            var socketFields = new SerializedObject(socket);
            socketFields.FindProperty("allowedRod").objectReferenceValue = grab;
            socketFields.FindProperty("maleShoulder").objectReferenceValue = shoulder;
            socketFields.FindProperty("mouth").objectReferenceValue = rodB.transform;
            socketFields.ApplyModifiedPropertiesWithoutUndo();

            var marker = root.transform.Find("Green Success Marker");
            if (marker == null)
                throw new Exception("Existing success marker is missing.");
            marker.localPosition = new Vector3(.15f, 1.43f, 1.55f);
            marker.GetComponent<Renderer>().sharedMaterial = green;
            marker.gameObject.SetActive(false);

            var status = root.transform.Find("Assembly UI/Status").GetComponent<Text>();
            status.text = "Insert pole A into pole B";
            status.color = Color.white;
            var controller = root.GetComponent<AssemblyMvpController>();
            var fields = new SerializedObject(controller);
            fields.FindProperty("rodA").objectReferenceValue = grab;
            fields.FindProperty("sleeveSocket").objectReferenceValue = socket;
            fields.FindProperty("sleeveRenderer").objectReferenceValue = sleeveRenderer;
            fields.FindProperty("statusText").objectReferenceValue = status;
            fields.FindProperty("successMarker").objectReferenceValue = marker.gameObject;
            fields.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, ModulePath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        var scene = SceneManager.GetSceneByPath(ScenePath);
        bool openedHere = !scene.isLoaded;
        if (openedHere)
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        try
        {
            int activeRigs = 0;
            foreach (var sceneRoot in scene.GetRootGameObjects())
                activeRigs += sceneRoot.GetComponentsInChildren<XROrigin>(false).Length;
            if (activeRigs != 1)
                throw new Exception("I02 requires exactly one enabled XR Origin; found " + activeRigs);
            EditorSceneManager.SaveScene(scene);
        }
        finally
        {
            if (openedHere)
                EditorSceneManager.CloseScene(scene, true);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("CAMPREADY_SLEEVE_UPDATED: one socket, one fixed pole, one active XR Origin");
    }

    static GameObject NewObject(string name, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go;
    }

    static GameObject Cylinder(string name, Transform parent, Vector3 position,
        float halfLength, float radius, Material material)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localRotation = Quaternion.Euler(0, 0, -90);
        go.transform.localScale = new Vector3(radius, halfLength, radius);
        go.GetComponent<Renderer>().sharedMaterial = material;
        return go;
    }

    static Material GetMaterial(string name, Color color, float metallic, float smoothness)
    {
        var path = Root + "/Materials/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new Exception("URP Lit shader missing.");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Metallic", metallic);
        material.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(material);
        return material;
    }

    internal static Mesh GetSleeveMesh(string path = SleeveMeshPath, float outer = .042f, float inner = .0305f, float depth = .18f)
    {
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        bool create = mesh == null;
        if (create) mesh = new Mesh { name = "Hollow Sleeve" };
        mesh.Clear();
        var vertices = new List<Vector3>();
        var normals = new List<Vector3>();
        var triangles = new List<int>();
        const int sides = 32;
        var back = Vector3.right * depth;
        for (int i = 0; i < sides; i++)
        {
            float a = 2f * Mathf.PI * i / sides;
            float b = 2f * Mathf.PI * (i + 1) / sides;
            var ra = new Vector3(0, Mathf.Cos(a), Mathf.Sin(a));
            var rb = new Vector3(0, Mathf.Cos(b), Mathf.Sin(b));
            var oa = ra * outer;
            var ob = rb * outer;
            var ia = ra * inner;
            var ib = rb * inner;
            AddFace(vertices, normals, triangles, oa, ob, ob + back, oa + back,
                ra, rb, rb, ra); // outward-facing outer wall
            AddFace(vertices, normals, triangles, ia, ia + back, ib + back, ib,
                -ra, -ra, -rb, -rb); // inward-facing bore
            AddFace(vertices, normals, triangles, oa, ia, ib, ob,
                Vector3.left, Vector3.left, Vector3.left, Vector3.left); // mouth annulus
            AddFace(vertices, normals, triangles, oa + back, ob + back, ib + back, ia + back,
                Vector3.right, Vector3.right, Vector3.right, Vector3.right); // rear annulus
        }
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        if (create) AssetDatabase.CreateAsset(mesh, path);
        else EditorUtility.SetDirty(mesh);
        return mesh;
    }

    static void AddFace(List<Vector3> vertices, List<Vector3> normals, List<int> triangles,
        Vector3 a, Vector3 b, Vector3 c, Vector3 d,
        Vector3 na, Vector3 nb, Vector3 nc, Vector3 nd)
    {
        int start = vertices.Count;
        vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
        normals.Add(na); normals.Add(nb); normals.Add(nc); normals.Add(nd);
        triangles.Add(start); triangles.Add(start + 1); triangles.Add(start + 2);
        triangles.Add(start); triangles.Add(start + 2); triangles.Add(start + 3);
    }
}


