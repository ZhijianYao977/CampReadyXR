using System;
using System.Linq;
using CampReadyXR.Assembly;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.UI;

public static partial class AssemblyFlowBuilder
{
    const string Root = "Assets/CampReadyXR/Modules/I02_Assembly/";
    const string ScenePath = "Assets/CampReadyXR/Modules/I02_Assembly/Scenes/I02_Assembly.unity";
    const float PoleRadius = .00475f;
    const float Segment = .40f;
    const float StakeRadius = .0025f;
    static readonly Vector3 Base = new Vector3(-.48f, 0, 1.94f);

    [MenuItem("CampReady XR/Set up I02 Four-Step Flow")]
    public static void Build()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode first.");
        var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(ScenePath);
        if (!scene.isLoaded) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        var roots = scene.GetRootGameObjects();
        if (roots.Any(go => go.GetComponent<AssemblyManager>() != null))
        {
            Debug.Log("I02 four-step flow already exists.");
            return;
        }

        var pole = roots.Single(go => go.GetComponent<AssemblyMvpController>() != null);
        var table = roots.Single(go => go.name == "Assembly Workbench");
        var floor = roots.Single(go => go.name == "Floor").transform;
        floor.localScale = new Vector3(6f, .1f, 7f);
        floor.position = new Vector3(0, -.05f, .65f);
        var flow = Child(floor, "Assembly Flow", Vector3.zero);
        flow.SetParent(null, false);
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(flow.gameObject, scene);
        var manager = flow.gameObject.AddComponent<AssemblyManager>();

        var metal = AssetDatabase.LoadAssetAtPath<Material>(Root + "Materials/Rod.mat");
        var dark = AssetDatabase.LoadAssetAtPath<Material>(Root + "Materials/Tip.mat");
        var blue = AssetDatabase.LoadAssetAtPath<Material>(Root + "Materials/SocketHighlight.mat");
        var fabric = Material("TentFabric", new Color(.22f, .27f, .21f));
        var hem = Material("TentHem", new Color(.45f, .38f, .28f));
        var webbing = Material("TentWebbing", new Color(.09f, .10f, .085f));
        var tent = Child(flow, "Flat Inner Tent", Base);
        Part(tent, "Bound Floor", PrimitiveType.Cube, new Vector3(0, .003f, 0),
            new Vector3(2.10f, .006f, 1.40f), hem);
        Cloth(tent, fabric);
        manager.finishedStakes = Child(flow, "Four Installed Stakes", Vector3.zero).gameObject;
        var target = Base + new Vector3(1.05f, 0f, -.70f);
        foreach (float x in new[] { -1.05f, 1.05f })
        foreach (float z in new[] { -.70f, .70f })
        {
            var corner = new Vector3(x, 0, z);
            Ring(tent, "Corner Loop", corner + Vector3.up * .01f, .018f, webbing);
            var installed = Child(manager.finishedStakes.transform, "Installed Hook", Base + corner + Vector3.up * .0175f);
            StakeShape(installed, metal, .0175f);
        }

        manager.stakeStep = Child(flow, "01 Secure the Tent Base", Vector3.zero).gameObject;
        var stakeStep = manager.stakeStep.transform;
        var stake = Child(stakeStep, "Grabbable Stake", target + new Vector3(-.15f, .83f, -.18f));
        StakeShape(stake, metal, .175f);
        var collider = stake.gameObject.AddComponent<BoxCollider>();
        collider.center = Vector3.down * .07f;
        collider.size = new Vector3(.075f, .19f, .075f);
        var body = stake.gameObject.AddComponent<Rigidbody>();
        body.useGravity = false;
        body.isKinematic = true;
        manager.stake = stake.gameObject.AddComponent<XRGrabInteractable>();
        manager.stake.movementType = XRBaseInteractable.MovementType.Kinematic;
        manager.stake.throwOnDetach = false;
        manager.stake.attachTransform = Child(stake, "Stake Grip", Vector3.down * .055f);
        var socket = Child(stakeStep, "Stake Socket", target + Vector3.up * .0175f);
        var trigger = socket.gameObject.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = .075f;
        manager.stakeSocket = socket.gameObject.AddComponent<XRSocketInteractor>();
        manager.stakeSocket.showInteractableHoverMeshes = false;
        // The socket offsets the grab attach point so the installed hook sits at ground level.
        manager.stakeSocket.attachTransform = Child(socket, "Stake Seat", Vector3.down * .055f);
        Ring(stakeStep, "Blue Stake Target", target + Vector3.up * .014f, .064f, blue);

        manager.poleStep = Child(flow, "02 Assemble the Tent Poles", Vector3.zero).gameObject;
        pole.transform.SetParent(manager.poleStep.transform, false);
        table.transform.SetParent(manager.poleStep.transform, false);
        table.transform.localScale = new Vector3(.41f, .78f / .945f, .48f);
        table.transform.localPosition = new Vector3(1.25f, 0, 1.14f);
        ConfigurePole(pole.transform);
        foreach (var component in pole.GetComponentsInChildren<Component>(true))
            PrefabUtility.RecordPrefabInstancePropertyModifications(component);
        PrefabUtility.RecordPrefabInstancePropertyModifications(pole.transform.Find("Assembly UI").gameObject);
        manager.poleAssembly = pole.GetComponent<AssemblyMvpController>();
        manager.poleSocket = pole.GetComponentInChildren<SleeveSocketInteractor>();

        manager.finishedPoles = Child(flow, "Two Full-Length Support Poles", Vector3.zero).gameObject;
        // Eight short sections per pole are a placeholder until the dome geometry is set.
        foreach (float z in new[] { 2.82f, 2.93f })
        {
            var longPole = Child(manager.finishedPoles.transform, "Full-Length Pole", new Vector3(-.24f, .006f, z));
            for (int i = 0; i < 8; i++)
            {
                float x = -1.6f + (i + .5f) * Segment;
                Cylinder(longPole, "Segment", new Vector3(x, 0, 0), Segment, PoleRadius, metal);
                if (i > 0) Cylinder(longPole, "Joint", new Vector3(x - .20f, 0, 0), .012f, .0052f, dark);
            }
        }

        manager.raiseStep = Child(flow, "03 Raise the Tent (Placeholder)", Vector3.zero).gameObject;
        manager.rainflyStep = Child(flow, "04 Attach the Rainfly (Placeholder)", Vector3.zero).gameObject;
        ConfigureRaiseStep(manager);
        ConfigureRainflyStep(manager);
        ImproveInteraction(manager, roots);
        ConfigureSmartResetAndSockets(manager, roots);
        BuildUi(manager);
        manager.finishedStakes.SetActive(false);
        manager.finishedPoles.SetActive(false);
        manager.poleStep.SetActive(false);
        manager.raiseStep.SetActive(false);
        manager.rainflyStep.SetActive(false);
        AssetDatabase.SaveAssets();
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save I02.");
        Debug.Log("CAMPREADY_I02_FLOW_SAVED");
    }

    static void ConfigurePole(Transform module)
    {
        var a = module.Find("Tent Pole A");
        var b = module.Find("Tent Pole B (Fixed)");
        a.localPosition = new Vector3(1.13f, .825f, 1.65f);
        b.localPosition = new Vector3(1.21f, .825f, 1.91f);
        Size(a.Find("Visible Aluminum Shaft"), 0, Segment, PoleRadius);
        Size(a.Find("Visible Insertion Pin"), .22f, .04f, .00375f);
        Size(a.Find("Shoulder Band"), .193f, .012f, .0051f);
        Size(a.Find("Aluminum Shaft"), 0, Segment, .035f);
        Size(a.Find("Insertion Tip"), .22f, .04f, .014f);
        a.Find("Male Shoulder").localPosition = Vector3.right * .20f;
        var sleeve = b.Find("Hollow Sleeve");
        sleeve.GetComponent<MeshFilter>().sharedMesh = AssemblySceneBuilder.GetSleeveMesh(
            Root + "Models/V2 Female Sleeve.asset", PoleRadius, .0039f, .05f);
        Size(b.Find("Aluminum Shaft"), .225f, .35f, PoleRadius);
        Size(b.Find("Sleeve Rear Band"), .047f, .006f, .005f);
        Size(b.Find("Recess Interior"), .05f, .001f, .0039f);
        var rim = b.Find("Socket Rim Highlight");
        rim.localScale = new Vector3(1f, .125f, .125f);
        rim.localPosition = new Vector3(-.0005f, 0, 0);
        var collider = b.GetComponent<BoxCollider>();
        collider.center = Vector3.right * .275f;
        collider.size = new Vector3(.25f, .015f, .015f);
        var socket = b.Find("Sleeve Socket");
        socket.GetComponent<SphereCollider>().radius = .105f;
        socket.Find("Attach").localPosition = Vector3.left * .20f;
        var fields = new SerializedObject(socket.GetComponent<SleeveSocketInteractor>());
        fields.FindProperty("maxShoulderDistance").floatValue = .10f;
        fields.ApplyModifiedPropertiesWithoutUndo();
        var arrow = module.Find("Insertion Direction Cue");
        arrow.localPosition = b.localPosition + new Vector3(-.04f, .035f, 0);
        arrow.localScale = Vector3.one * .25f;
        var marker = module.Find("Green Success Marker");
        marker.localPosition = b.localPosition + Vector3.up * .06f;
        marker.localScale = Vector3.one * .028f;
        module.Find("Assembly UI").gameObject.SetActive(false);
    }

    static void Size(Transform piece, float x, float length, float radius)
    {
        piece.localPosition = Vector3.right * x;
        piece.localScale = new Vector3(radius, length * .5f, radius);
    }

    static void Cloth(Transform parent, Material material)
    {
        const int side = 7;
        var vertices = new Vector3[side * side];
        var triangles = new int[(side - 1) * (side - 1) * 6];
        int t = 0;
        for (int z = 0; z < side; z++)
        for (int x = 0; x < side; x++)
        {
            bool edge = x == 0 || z == 0 || x == side - 1 || z == side - 1;
            int i = z * side + x;
            float fold = edge ? 0f : ((x * 19 + z * 11 + x * z * 3) % 7) * .0035f;
            vertices[i] = new Vector3(-1.01f + 2.02f * x / (side - 1), .008f + fold,
                -.66f + 1.32f * z / (side - 1));
            if (x == side - 1 || z == side - 1) continue;
            triangles[t++] = i; triangles[t++] = i + side; triangles[t++] = i + 1;
            triangles[t++] = i + 1; triangles[t++] = i + side; triangles[t++] = i + side + 1;
        }
        var mesh = new Mesh { name = "Flat Inner Tent Fabric", vertices = vertices, triangles = triangles };
        mesh.RecalculateNormals();
        AssetDatabase.CreateAsset(mesh, Root + "Models/Flat Inner Tent Fabric.asset");
        var surface = Child(parent, "Folded Fabric", Vector3.zero);
        surface.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        surface.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    static void StakeShape(Transform parent, Material material, float exposedStem)
    {
        var elbow = new Vector3(0, -.004f, 0);
        var crown = new Vector3(-.005f, 0, 0);
        var bend = new Vector3(-.013f, 0, 0);
        var end = new Vector3(-.015f, -.005f, 0);
        SegmentBetween(parent, Vector3.down * exposedStem, elbow, material);
        SegmentBetween(parent, elbow, crown, material);
        SegmentBetween(parent, crown, bend, material);
        SegmentBetween(parent, bend, end, material);
        foreach (var point in new[] { elbow, crown, bend, end })
            Part(parent, "Hook Curve", PrimitiveType.Sphere, point, Vector3.one * (.005f), material);
    }

    static void SegmentBetween(Transform parent, Vector3 a, Vector3 b, Material material)
    {
        var segment = Part(parent, "Stake Metal", PrimitiveType.Cylinder, (a + b) * .5f,
            new Vector3(StakeRadius, Vector3.Distance(a, b) * .5f, StakeRadius), material);
        segment.localRotation = Quaternion.FromToRotation(Vector3.up, b - a);
    }

    static void Ring(Transform parent, string name, Vector3 position, float radius, Material material)
    {
        var ring = Child(parent, name, position);
        ring.localRotation = Quaternion.Euler(0, 0, -90);
        ring.localScale = Vector3.one * (radius / .044f);
        ring.gameObject.AddComponent<MeshFilter>().sharedMesh =
            AssetDatabase.LoadAssetAtPath<Mesh>(Root + "Models/SocketRimMesh.asset");
        ring.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    static void Cylinder(Transform parent, string name, Vector3 position, float length, float radius, Material mat)
    {
        Part(parent, name, PrimitiveType.Cylinder, position, new Vector3(radius, length * .5f, radius), mat)
            .localRotation = Quaternion.Euler(0, 0, -90);
    }

    static Transform Part(Transform parent, string name, PrimitiveType primitive, Vector3 position,
        Vector3 scale, Material material)
    {
        var go = GameObject.CreatePrimitive(primitive);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = material;
        UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
        return go.transform;
    }

    static Transform Child(Transform parent, string name, Vector3 position)
    {
        var child = new GameObject(name).transform;
        child.SetParent(parent, false);
        child.localPosition = position;
        return child;
    }

    static Material Material(string name, Color color)
    {
        var path = Root + "Materials/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;
        material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
        material.SetFloat("_Smoothness", .18f);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    static void BuildUi(AssemblyManager manager)
    {
        var panel = new GameObject("Assembly Instructions", typeof(RectTransform), typeof(Canvas),
            typeof(TrackedDeviceGraphicRaycaster));
        panel.transform.SetParent(manager.transform, false);
        panel.transform.localPosition = new Vector3(.05f, 1.72f, 2.36f);
        panel.transform.localScale = Vector3.one * .0017f;
        ((RectTransform)panel.transform).sizeDelta = new Vector2(700, 235);
        panel.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
        var backdrop = Ui<Image>(panel.transform, "Panel", 0, 700, 235);
        backdrop.color = new Color(.045f, .095f, .09f, .96f);
        backdrop.raycastTarget = false;
        manager.progress = Label(panel.transform, "STEP 1 / 4", 83, 21, .5f);
        manager.title = Label(panel.transform, "Secure the Tent Base", 42, 34, 1f);
        manager.hint = Label(panel.transform, "Grab the stake and release it over the blue corner loop.", -11, 24, 1f);
        var button = Ui<Image>(panel.transform, "Reset Button", -79, 156, 48);
        button.color = new Color(.16f, .32f, .29f, 1);
        manager.reset = button.gameObject.AddComponent<Button>();
        manager.reset.targetGraphic = button;
        Label(button.transform, "RESET", 0, 23, 1f);
    }

    static Text Label(Transform parent, string content, float y, int size, float brightness)
    {
        var label = Ui<Text>(parent, content, y, 650, 54);
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.text = content;
        label.fontSize = size;
        label.fontStyle = FontStyle.Bold;
        label.color = new Color(brightness, 1f, .94f);
        label.alignment = TextAnchor.MiddleCenter;
        label.raycastTarget = false;
        return label;
    }

    static T Ui<T>(Transform parent, string name, float y, float width, float height) where T : Graphic
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(T));
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.anchoredPosition = new Vector2(0, y);
        rect.sizeDelta = new Vector2(width, height);
        return go.GetComponent<T>();
    }
}





