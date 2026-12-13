using System;
using System.Linq;
using CampReadyXR.Assembly;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

public static partial class AssemblyFlowBuilder
{
    const float TentHeight = 1.10f;
    const int PoleSections = 8;
    static readonly Vector3 Corner = new Vector3(1.05f, 0, -.70f);

    [MenuItem("CampReady XR/Set up I02 Raise the Tent")]
    public static void BuildRaiseStep()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode first.");
        var scene = SceneManager.GetSceneByPath(ScenePath);
        if (!scene.isLoaded) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        var manager = scene.GetRootGameObjects().Select(go => go.GetComponent<AssemblyManager>())
            .First(flow => flow != null);
        ConfigureRaiseStep(manager);
        AssetDatabase.SaveAssets();
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save I02.");
        Debug.Log("CAMPREADY_I02_RAISE_SAVED");
    }

    static void ConfigureRaiseStep(AssemblyManager manager)
    {
        if (manager.bentPole != null) return;
        var flatTent = manager.transform.Find("Flat Inner Tent");
        manager.flatFabric = flatTent.Find("Folded Fabric").gameObject;
        var stage = manager.raiseStep.transform;
        stage.name = "03 Raise the Tent";
        manager.raisedTent = Child(flatTent, "Raised Inner Tent", Vector3.zero).gameObject;
        var metal = AssetDatabase.LoadAssetAtPath<Material>(Root + "Materials/Rod.mat");
        var guide = AssetDatabase.LoadAssetAtPath<Material>(Root + "Materials/SocketHighlight.mat");
        var fabric = AssetDatabase.LoadAssetAtPath<Material>(Root + "Materials/TentFabric.mat");
        var hem = AssetDatabase.LoadAssetAtPath<Material>(Root + "Materials/TentHem.mat");

        var firstPole = manager.finishedPoles.transform.GetChild(0);
        var secondPole = manager.finishedPoles.transform.GetChild(1);
        manager.straightPole = firstPole.gameObject;
        var points = ArchPoints(Corner);
        float arcLength = 0f;
        for (int i = 1; i < points.Length; i++) arcLength += Vector3.Distance(points[i - 1], points[i]);
        ResizeStraightPole(firstPole, arcLength);
        ResizeStraightPole(secondPole, arcLength);

        var tipSeat = flatTent.position + Corner + Vector3.up * .016f;
        var poleRoot = Child(stage, "Grabbable Pre-Bent Pole", tipSeat + new Vector3(.26f, .37f, -.26f));
        CopyPole(firstPole, poleRoot, points);
        Part(poleRoot, "Insertion Peg", PrimitiveType.Cylinder, Vector3.up * .013f,
            new Vector3(PoleRadius, .013f, PoleRadius), metal);
        var tipCollider = poleRoot.gameObject.AddComponent<SphereCollider>();
        tipCollider.center = Vector3.up * .04f;
        tipCollider.radius = .077f;
        var rigidbody = poleRoot.gameObject.AddComponent<Rigidbody>();
        rigidbody.isKinematic = true;
        rigidbody.useGravity = false;
        manager.bentPole = poleRoot.gameObject.AddComponent<XRGrabInteractable>();
        manager.bentPole.movementType = XRBaseInteractable.MovementType.Kinematic;
        manager.bentPole.throwOnDetach = false;
        manager.bentPole.attachTransform = Child(poleRoot, "Pole End", Vector3.zero);

        var target = Child(stage, "Corner Grommet Socket", tipSeat);
        var trigger = target.gameObject.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = .115f;
        var socket = target.gameObject.AddComponent<SleeveSocketInteractor>();
        socket.attachTransform = target;
        socket.showInteractableHoverMeshes = false;
        var config = new SerializedObject(socket);
        config.FindProperty("allowedRod").objectReferenceValue = manager.bentPole;
        config.FindProperty("maleShoulder").objectReferenceValue = manager.bentPole.attachTransform;
        config.FindProperty("mouth").objectReferenceValue = target;
        config.FindProperty("maxShoulderDistance").floatValue = .11f;
        config.FindProperty("maxAxisAngle").floatValue = 50f;
        config.ApplyModifiedPropertiesWithoutUndo();
        manager.raiseSocket = socket;
        Ring(flatTent, "Pole Grommet", Corner + Vector3.up * .015f, .014f, metal);
        Ring(stage, "Blue Pole Insertion Target", tipSeat + Vector3.up * .005f, .067f, guide);

        var dome = manager.raisedTent.transform;
        Dome(dome, fabric, hem);
        var crossCorner = new Vector3(-Corner.x, 0f, Corner.z);
        CopyPole(firstPole, Child(dome, "Support Pole A", Corner + Vector3.up * .016f), points);
        CopyPole(secondPole, Child(dome, "Support Pole B", crossCorner + Vector3.up * .016f),
            ArchPoints(crossCorner));
        manager.raisedTent.SetActive(false);
    }

    static Vector3[] ArchPoints(Vector3 corner)
    {
        var points = new Vector3[PoleSections + 1];
        for (int i = 0; i <= PoleSections; i++)
        {
            float t = (float)i / PoleSections;
            points[i] = -2f * corner * t + Vector3.up * ((TentHeight - .016f) * Mathf.Sin(Mathf.PI * t));
        }
        return points;
    }

    static void ResizeStraightPole(Transform pole, float length)
    {
        float section = length / PoleSections;
        int i = 0;
        foreach (Transform segment in pole)
        {
            bool joint = segment.name == "Joint";
            if (!joint)
            {
                Size(segment, -length * .5f + (i + .5f) * section, section, PoleRadius);
                i++;
            }
            else
            {
                segment.localPosition = Vector3.right * (-length * .5f + (i - 1) * section);
            }
        }
    }

    static void CopyPole(Transform source, Transform parent, Vector3[] points)
    {
        int i = 0;
        foreach (Transform piece in source)
        {
            bool joint = piece.name == "Joint";
            var copy = UnityEngine.Object.Instantiate(piece.gameObject, parent, false).transform;
            copy.name = piece.name;
            int index = joint ? i - 1 : i++;
            var axis = points[index + 1] - points[index];
            if (joint) axis += points[index] - points[index - 1];
            copy.localPosition = joint ? points[index] : (points[index] + points[index + 1]) * .5f;
            copy.localRotation = Quaternion.FromToRotation(Vector3.up, axis);
            if (!joint) copy.localScale = new Vector3(PoleRadius, axis.magnitude * .5f, PoleRadius);
        }
    }

    static void Dome(Transform parent, Material fabric, Material hem)
    {
        const string meshPath = Root + "Models/Raised Inner Tent.asset";
        const int rows = PoleSections / 2;
        Vector3[] perimeter = {
            new Vector3(1.05f, 0, -.70f), new Vector3(0, 0, -.70f),
            new Vector3(-1.05f, 0, -.70f), new Vector3(-1.05f, 0, 0),
            new Vector3(-1.05f, 0, .70f), new Vector3(0, 0, .70f),
            new Vector3(1.05f, 0, .70f), new Vector3(1.05f, 0, 0)
        };
        var faces = new System.Collections.Generic.List<Vector3>();
        var main = new System.Collections.Generic.List<int>();
        var trim = new System.Collections.Generic.List<int>();
        for (int row = 0; row < rows; row++)
        for (int k = 0; k < perimeter.Length; k++)
        {
            int next = (k + 1) % perimeter.Length;
            Vector3 a = PanelPoint(perimeter[k], row, rows);
            Vector3 b = PanelPoint(perimeter[next], row, rows);
            Vector3 c = PanelPoint(perimeter[next], row + 1, rows);
            Vector3 d = PanelPoint(perimeter[k], row + 1, rows);
            AddPanel(faces, row == 0 ? trim : main, a, b, d);
            if (row + 1 != rows) AddPanel(faces, row == 0 ? trim : main, b, c, d);
        }

        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
        if (mesh == null)
        {
            mesh = new Mesh { name = "Raised Inner Tent Panels" };
            AssetDatabase.CreateAsset(mesh, meshPath);
        }
        mesh.Clear();
        mesh.SetVertices(faces);
        mesh.subMeshCount = 2;
        mesh.SetTriangles(main, 0);
        mesh.SetTriangles(trim, 1);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        EditorUtility.SetDirty(mesh);
        var textile = Child(parent, "Inner Tent Panels", Vector3.zero);
        textile.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        textile.gameObject.AddComponent<MeshRenderer>().sharedMaterials = new[] { fabric, hem };
    }

    static Vector3 PanelPoint(Vector3 perimeter, int row, int rows)
    {
        float t = (float)row / rows;
        return perimeter * (1f - t) + Vector3.up * (.008f + (TentHeight - .016f) * Mathf.Sin(t * Mathf.PI * .5f));
    }

    static void AddPanel(System.Collections.Generic.List<Vector3> faces,
        System.Collections.Generic.List<int> triangles, Vector3 a, Vector3 b, Vector3 c)
    {
        triangles.Add(faces.Count);
        triangles.Add(faces.Count + 1);
        triangles.Add(faces.Count + 2);
        faces.Add(a);
        faces.Add(b);
        faces.Add(c);
    }
}
