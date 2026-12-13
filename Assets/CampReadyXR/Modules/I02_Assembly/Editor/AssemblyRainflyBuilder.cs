using System;
using System.Collections.Generic;
using System.Linq;
using CampReadyXR.Assembly;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

public static partial class AssemblyFlowBuilder
{
    [MenuItem("CampReady XR/Set up I02 Attach the Rainfly")]
    public static void BuildRainflyStep()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode first.");
        var scene = SceneManager.GetSceneByPath(ScenePath);
        if (!scene.isLoaded) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        var manager = scene.GetRootGameObjects().Select(go => go.GetComponent<AssemblyManager>())
            .First(flow => flow != null);
        ConfigureRainflyStep(manager);
        AssetDatabase.SaveAssets();
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save I02.");
        Debug.Log("CAMPREADY_I02_RAINFLY_SAVED");
    }

    static void ConfigureRainflyStep(AssemblyManager manager)
    {
        if (manager.rainflyBuckle != null) return;
        var tent = manager.transform.Find("Flat Inner Tent");
        var stage = manager.rainflyStep.transform;
        stage.name = "04 Attach the Rainfly";
        var olive = Material("Rainfly Olive", new Color(.30f, .34f, .105f));
        var trim = Material("Rainfly Trim", new Color(.19f, .23f, .070f));
        var hardware = AssetDatabase.LoadAssetAtPath<Material>(Root + "Materials/TentWebbing.mat");
        var blue = AssetDatabase.LoadAssetAtPath<Material>(Root + "Materials/SocketHighlight.mat");

        Vector3 seat = tent.position + Corner + Vector3.up * .054f;
        var buckle = Child(stage, "Grabbable Rainfly Buckle", seat + new Vector3(.27f, .70f, -.11f));
        BuckleFrame(buckle, hardware);
        Part(buckle, "Webbing Tab", PrimitiveType.Cube, new Vector3(.023f, 0, 0),
            new Vector3(.037f, .002f, .016f), hardware);
        var grabArea = buckle.gameObject.AddComponent<SphereCollider>();
        grabArea.radius = .057f;
        var body = buckle.gameObject.AddComponent<Rigidbody>();
        body.useGravity = false;
        body.isKinematic = true;
        manager.rainflyBuckle = buckle.gameObject.AddComponent<XRGrabInteractable>();
        manager.rainflyBuckle.movementType = XRBaseInteractable.MovementType.Kinematic;
        manager.rainflyBuckle.throwOnDetach = false;
        manager.rainflyBuckle.attachTransform = buckle;

        var target = Child(stage, "Corner Buckle Socket", seat);
        var trigger = target.gameObject.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = .105f;
        var socket = target.gameObject.AddComponent<SleeveSocketInteractor>();
        socket.attachTransform = target;
        socket.showInteractableHoverMeshes = false;
        var fields = new SerializedObject(socket);
        fields.FindProperty("allowedRod").objectReferenceValue = manager.rainflyBuckle;
        fields.FindProperty("maleShoulder").objectReferenceValue = buckle;
        fields.FindProperty("mouth").objectReferenceValue = target;
        fields.FindProperty("maxShoulderDistance").floatValue = .10f;
        fields.FindProperty("maxAxisAngle").floatValue = 65f;
        fields.ApplyModifiedPropertiesWithoutUndo();
        manager.rainflySocket = socket;
        BuckleFrame(Child(stage, "Fixed Corner Buckle", seat - Vector3.up * .006f), hardware);
        Ring(stage, "Blue Buckle Target", seat + Vector3.up * .003f, .064f, blue);

        var cover = Child(tent, "Installed Rainfly", Vector3.zero);
        manager.installedRainfly = cover.gameObject;
        RainflyPanels(cover, olive, trim);
        foreach (float x in new[] { -1.05f, 1.05f })
        foreach (float z in new[] { -.70f, .70f })
        {
            var corner = new Vector3(x, .054f, z);
            BuckleFrame(Child(cover, "Fastened Buckle", corner), hardware);
            var tie = new Vector3(x * 1.045f, .112f, z * 1.055f);
            var delta = tie - corner;
            Part(cover, "Corner Webbing", PrimitiveType.Cube, (tie + corner) * .5f,
                new Vector3(.012f, delta.magnitude, .003f), hardware)
                .localRotation = Quaternion.FromToRotation(Vector3.up, delta);
        }
        cover.gameObject.SetActive(false);
    }

    static void BuckleFrame(Transform parent, Material material)
    {
        foreach (float z in new[] { -.008f, .008f })
            Part(parent, "Buckle Rail", PrimitiveType.Cube, new Vector3(0, 0, z),
                new Vector3(.020f, .006f, .004f), material);
        foreach (float x in new[] { -.008f, .008f })
            Part(parent, "Buckle Bar", PrimitiveType.Cube, new Vector3(x, 0, 0),
                new Vector3(.004f, .006f, .014f), material);
    }

    static void RainflyPanels(Transform cover, Material olive, Material trim)
    {
        const string meshPath = Root + "Models/Rainfly Panels.asset";
        const int rows = PoleSections / 2;
        Vector3[] perimeter = {
            new Vector3(1.05f, 0, -.70f), new Vector3(0, 0, -.70f),
            new Vector3(-1.05f, 0, -.70f), new Vector3(-1.05f, 0, 0),
            new Vector3(-1.05f, 0, .70f), new Vector3(0, 0, .70f),
            new Vector3(1.05f, 0, .70f), new Vector3(1.05f, 0, 0)
        };
        var faces = new List<Vector3>();
        var main = new List<int>();
        var hem = new List<int>();
        for (int row = 0; row < rows; row++)
        for (int k = 0; k < perimeter.Length; k++)
        {
            int next = (k + 1) % perimeter.Length;
            Vector3 a = FlyPoint(perimeter[k], row, rows, k == 1);
            Vector3 b = FlyPoint(perimeter[next], row, rows, next == 1);
            Vector3 c = FlyPoint(perimeter[next], row + 1, rows, next == 1);
            Vector3 d = FlyPoint(perimeter[k], row + 1, rows, k == 1);
            AddPanel(faces, row == 0 ? hem : main, a, b, d);
            if (row + 1 != rows) AddPanel(faces, row == 0 ? hem : main, b, c, d);
        }

        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
        if (mesh == null)
        {
            mesh = new Mesh { name = "Rainfly With Front Opening" };
            AssetDatabase.CreateAsset(mesh, meshPath);
        }
        mesh.Clear();
        mesh.SetVertices(faces);
        mesh.subMeshCount = 2;
        mesh.SetTriangles(main, 0);
        mesh.SetTriangles(hem, 1);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        EditorUtility.SetDirty(mesh);
        var textile = Child(cover, "Olive Rainfly With Front Opening", Vector3.zero);
        textile.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        textile.gameObject.AddComponent<MeshRenderer>().sharedMaterials = new[] { olive, trim };
    }

    static Vector3 FlyPoint(Vector3 perimeter, int row, int rows, bool frontCenter)
    {
        Vector3 point = PanelPoint(perimeter, row, rows);
        point.x *= 1.047f;
        point.z *= 1.075f;
        point.y += Mathf.Lerp(.103f, .042f, (float)row / rows);
        // Lift the front edge to leave the inner tent entrance exposed.
        if (frontCenter && row < 2)
            point.y += row == 0 ? .50f : .28f;
        return point;
    }
}
