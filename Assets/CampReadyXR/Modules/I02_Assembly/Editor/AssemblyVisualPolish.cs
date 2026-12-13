using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class AssemblyVisualPolish
{
    const string Root = "Assets/CampReadyXR/Modules/I02_Assembly";
    const string PrefabPath = Root + "/Prefabs/AssemblyModule.prefab";
    const string ScenePath = "Assets/CampReadyXR/Modules/I02_Assembly/Scenes/I02_Assembly.unity";
    [MenuItem("CampReady XR/Repair I02 Sleeve Mesh")]
    public static void RepairSleeveMesh()
    {
        if (EditorApplication.isPlaying) throw new Exception("Leave Play Mode before repairing I02.");
        var sleeveMesh = AssemblySceneBuilder.GetSleeveMesh();
        var rimMesh = RimMesh();
        if (sleeveMesh.vertexCount != 512 || sleeveMesh.triangles.Length != 768 ||
            sleeveMesh.normals.Length != sleeveMesh.vertexCount)
            throw new Exception("Sleeve mesh topology validation failed.");
        var prefab = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            var b = Required(prefab.transform, "Tent Pole B (Fixed)");
            Required(b, "Hollow Sleeve").GetComponent<MeshFilter>().sharedMesh = sleeveMesh;
            Required(b, "Socket Rim Highlight").GetComponent<MeshFilter>().sharedMesh = rimMesh;
            var band = Required(b, "Sleeve Rear Band");
            band.localScale = new Vector3(.043f, .012f, .043f);
            var interior = Required(b, "Recess Interior");
            interior.localScale = new Vector3(.0305f, .002f, .0305f);
            PrefabUtility.SaveAsPrefabAsset(prefab, PrefabPath);
        }
        finally { PrefabUtility.UnloadPrefabContents(prefab); }
        AssetDatabase.SaveAssets();
        Debug.Log("CAMPREADY_SLEEVE_MESH_REPAIRED: 32 segments, 4 surfaces, 512 vertices, 256 triangles");
    }

    [MenuItem("CampReady XR/Polish I02 Assembly Visuals")]
    public static void Polish()
    {
        if (EditorApplication.isPlaying) throw new Exception("Leave Play Mode before polishing I02.");
        var metal = Material("Rod", new Color(.73f, .78f, .82f), .82f, .66f);
        var darkMetal = Material("Tip", new Color(.42f, .48f, .53f), .78f, .53f);
        var accent = Material("SocketHighlight", new Color(.18f, .76f, .88f), .25f, .65f);
        accent.EnableKeyword("_EMISSION");
        accent.SetColor("_EmissionColor", new Color(.05f, .48f, .65f));
        EditorUtility.SetDirty(accent);
        var wood = Material("WorkbenchWood", new Color(.40f, .24f, .12f), 0f, .24f);
        var woodEdge = Material("WorkbenchEdge", new Color(.25f, .14f, .07f), 0f, .2f);

        var prefab = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            var a = Required(prefab.transform, "Tent Pole A");
            var b = Required(prefab.transform, "Tent Pole B (Fixed)");
            var aShaft = Required(a, "Aluminum Shaft");
            var tip = Required(a, "Insertion Tip");
            var bShaft = Required(b, "Aluminum Shaft");
            var sleeve = Required(b, "Hollow Sleeve");
            // Preserve the existing grab colliders and socket. Only the displayed shaft becomes slimmer.
            aShaft.GetComponent<Renderer>().enabled = false;
            tip.GetComponent<Renderer>().enabled = false;
            ReplaceCylinder(a, "Visible Aluminum Shaft", Vector3.zero, .5f, .036f, metal);
            ReplaceCylinder(a, "Visible Insertion Pin", new Vector3(.575f, 0, 0), .075f, .024f, darkMetal);
            ReplaceCylinder(a, "Shoulder Band", new Vector3(.49f, 0, 0), .012f, .042f, darkMetal);
            bShaft.localScale = new Vector3(.036f, .41f, .036f);
            bShaft.GetComponent<Renderer>().sharedMaterial = metal;
            sleeve.GetComponent<Renderer>().sharedMaterial = metal;
            ReplaceCylinder(b, "Sleeve Rear Band", new Vector3(.17f, 0, 0), .012f, .043f, darkMetal);
            var rim = FindOrCreate(b, "Socket Rim Highlight");
            rim.localPosition = new Vector3(-.003f, 0, 0);
            rim.localRotation = Quaternion.identity;
            var filter = rim.GetComponent<MeshFilter>();
            if (filter == null) filter = rim.gameObject.AddComponent<MeshFilter>();
            filter.sharedMesh = RimMesh();
            var renderer = rim.GetComponent<MeshRenderer>();
            if (renderer == null) renderer = rim.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = accent;
            ReplaceArrow(prefab.transform, accent);
            StyleUi(Required(prefab.transform, "Assembly UI"));
            var marker = Required(prefab.transform, "Green Success Marker");
            marker.localScale = Vector3.one * .085f;
            PrefabUtility.SaveAsPrefabAsset(prefab, PrefabPath);
        }
        finally { PrefabUtility.UnloadPrefabContents(prefab); }

        var scene = SceneManager.GetSceneByPath(ScenePath);
        bool opened = !scene.isLoaded;
        if (opened) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        try
        {
            ReplaceWorkbench(scene, wood, woodEdge);
            EditorSceneManager.SaveScene(scene);
        }
        finally { if (opened) EditorSceneManager.CloseScene(scene, true); }
        AssetDatabase.SaveAssets();
        Debug.Log("CAMPREADY_ASSEMBLY_VISUALS_UPDATED: prefab, workbench, socket cue, world UI");
    }

    static Transform Required(Transform parent, string path)
    {
        var result = parent.Find(path);
        if (result == null) throw new Exception("Missing existing Assembly object: " + path);
        return result;
    }

    static Transform FindOrCreate(Transform parent, string name)
    {
        var child = parent.Find(name);
        if (child != null) return child;
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go.transform;
    }

    static GameObject ReplacePrimitive(Transform parent, string name, PrimitiveType type,
        Vector3 position, Vector3 scale, Material material, Quaternion rotation)
    {
        var old = parent.Find(name);
        if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localRotation = rotation;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = material;
        UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    static void ReplaceCylinder(Transform parent, string name, Vector3 position,
        float halfLength, float radius, Material material)
    {
        ReplacePrimitive(parent, name, PrimitiveType.Cylinder, position,
            new Vector3(radius, halfLength, radius), material, Quaternion.Euler(0, 0, -90));
    }

    static Material Material(string name, Color color, float metallic, float smoothness)
    {
        var path = Root + "/Materials/" + name + ".mat";
        var result = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (result == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new Exception("URP Lit shader is missing.");
            result = new Material(shader);
            AssetDatabase.CreateAsset(result, path);
        }
        result.SetColor("_BaseColor", color);
        result.SetFloat("_Metallic", metallic);
        result.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(result);
        return result;
    }

    internal static Mesh RimMesh()
    {
        const string path = Root + "/Models/SocketRimMesh.asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        bool isNew = mesh == null;
        if (isNew) mesh = new Mesh { name = "Socket Rim Highlight" };
        const int sides = 32;
        var vertices = new Vector3[sides * 4];
        var triangles = new int[sides * 6];
        for (int i = 0; i < sides; i++)
        {
            float a = i * Mathf.PI * 2f / sides;
            float b = (i + 1) * Mathf.PI * 2f / sides;
            int v = i * 4, t = i * 6;
            vertices[v] = new Vector3(0, .044f * Mathf.Cos(a), .044f * Mathf.Sin(a));
            vertices[v + 1] = new Vector3(0, .032f * Mathf.Cos(a), .032f * Mathf.Sin(a));
            vertices[v + 2] = new Vector3(0, .032f * Mathf.Cos(b), .032f * Mathf.Sin(b));
            vertices[v + 3] = new Vector3(0, .044f * Mathf.Cos(b), .044f * Mathf.Sin(b));
            triangles[t] = v; triangles[t + 1] = v + 1; triangles[t + 2] = v + 2;
            triangles[t + 3] = v; triangles[t + 4] = v + 2; triangles[t + 5] = v + 3;
        }
        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        if (isNew) AssetDatabase.CreateAsset(mesh, path);
        else EditorUtility.SetDirty(mesh);
        return mesh;
    }

    static void ReplaceArrow(Transform parent, Material material)
    {
        var old = parent.Find("Insertion Direction Cue");
        if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
        var cue = new GameObject("Insertion Direction Cue").transform;
        cue.SetParent(parent, false);
        cue.localPosition = new Vector3(-.13f, 1.38f, 1.55f);
        var noRotation = Quaternion.identity;
        ReplacePrimitive(cue, "Arrow Shaft", PrimitiveType.Cube, new Vector3(-.13f, 0, 0),
            new Vector3(.34f, .009f, .009f), material, noRotation);
        ReplacePrimitive(cue, "Arrow Head Upper", PrimitiveType.Cube, new Vector3(.015f, .025f, 0),
            new Vector3(.085f, .009f, .009f), material, Quaternion.Euler(0, 0, -35));
        ReplacePrimitive(cue, "Arrow Head Lower", PrimitiveType.Cube, new Vector3(.015f, -.025f, 0),
            new Vector3(.085f, .009f, .009f), material, Quaternion.Euler(0, 0, 35));
    }

    static void StyleUi(Transform canvasTransform)
    {
        var canvas = canvasTransform.GetComponent<Canvas>();
        if (canvas == null || canvas.renderMode != RenderMode.WorldSpace)
            throw new Exception("Existing Assembly UI is not a World Space Canvas.");
        canvasTransform.localPosition = new Vector3(0, 1.88f, 2.25f);
        canvasTransform.localRotation = Quaternion.identity;
        canvasTransform.localScale = Vector3.one * .0018f;
        var canvasRect = (RectTransform)canvasTransform;
        canvasRect.sizeDelta = new Vector2(640, 255);
        var background = UiImage(canvasTransform, "Panel Background", new Color(.035f, .075f, .09f, .88f),
            Vector2.zero, new Vector2(640, 255));
        background.SetAsFirstSibling();
        UiImage(canvasTransform, "Accent Bar", new Color(.15f, .76f, .84f, 1f),
            new Vector2(0, 123), new Vector2(640, 9));
        UiText(canvasTransform, "Title", "POLE ASSEMBLY", 33, FontStyle.Bold,
            new Color(.91f, .97f, .98f), new Vector2(0, 82), new Vector2(580, 48));
        UiText(canvasTransform, "Steps", "GRAB POLE A   /   ALIGN THE PIN   /   RELEASE", 20,
            FontStyle.Normal, new Color(.61f, .82f, .86f), new Vector2(0, 39), new Vector2(590, 34));
        var status = Required(canvasTransform, "Status").GetComponent<Text>();
        status.fontSize = 25;
        status.fontStyle = FontStyle.Bold;
        status.alignment = TextAnchor.MiddleCenter;
        status.raycastTarget = false;
        var statusRect = status.rectTransform;
        statusRect.anchoredPosition = new Vector2(0, -9);
        statusRect.sizeDelta = new Vector2(580, 42);
        var buttonTransform = Required(canvasTransform, "Reset Button");
        var buttonRect = (RectTransform)buttonTransform;
        buttonRect.anchoredPosition = new Vector2(0, -79);
        buttonRect.sizeDelta = new Vector2(190, 55);
        var buttonImage = buttonTransform.GetComponent<Image>();
        buttonImage.color = new Color(.19f, .72f, .78f);
        var label = buttonTransform.GetComponentInChildren<Text>(true);
        if (label != null)
        {
            label.text = "RESET";
            label.fontSize = 24;
            label.fontStyle = FontStyle.Bold;
            label.color = new Color(.03f, .12f, .15f);
        }
    }

    static RectTransform UiRect(Transform parent, string name)
    {
        var child = parent.Find(name);
        if (child == null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            child = go.transform;
        }
        var rect = child as RectTransform;
        if (rect == null) throw new Exception("Existing UI child needs a RectTransform: " + name);
        return rect;
    }

    static RectTransform UiImage(Transform parent, string name, Color color,
        Vector2 position, Vector2 size)
    {
        var rect = UiRect(parent, name);
        var child = rect.transform;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        var image = child.GetComponent<Image>();
        if (image == null) image = child.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return rect;
    }

    static void UiText(Transform parent, string name, string content, int fontSize,
        FontStyle style, Color color, Vector2 position, Vector2 size)
    {
        var rect = UiRect(parent, name);
        var child = rect.transform;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        var text = child.GetComponent<Text>();
        if (text == null) text = child.gameObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = content;
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
    }

    static void ReplaceWorkbench(Scene scene, Material wood, Material edge)
    {
        foreach (var sceneRoot in scene.GetRootGameObjects())
            if (sceneRoot.name == "Assembly Workbench") UnityEngine.Object.DestroyImmediate(sceneRoot);
        var table = new GameObject("Assembly Workbench");
        SceneManager.MoveGameObjectToScene(table, scene);
        ReplacePrimitive(table.transform, "Top", PrimitiveType.Cube, new Vector3(0, .9f, 1.35f),
            new Vector3(2.6f, .09f, 1.7f), wood, Quaternion.identity);
        ReplacePrimitive(table.transform, "Front Apron", PrimitiveType.Cube, new Vector3(0, .78f, .57f),
            new Vector3(2.5f, .18f, .06f), edge, Quaternion.identity);
        ReplacePrimitive(table.transform, "Back Apron", PrimitiveType.Cube, new Vector3(0, .78f, 2.13f),
            new Vector3(2.5f, .18f, .06f), edge, Quaternion.identity);
        foreach (float x in new[] { -1.14f, 1.14f })
            foreach (float z in new[] { .68f, 2.02f })
                ReplacePrimitive(table.transform, "Leg " + x + " " + z, PrimitiveType.Cube,
                    new Vector3(x, .43f, z), new Vector3(.12f, .86f, .12f), edge, Quaternion.identity);
    }
}






