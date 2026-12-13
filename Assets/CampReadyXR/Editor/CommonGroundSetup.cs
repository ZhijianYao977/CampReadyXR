using System;
using System.Linq;
using CampReadyXR;
using CampReadyXR.Assembly;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

public static class CommonGroundSetup
{
    internal const string GroundPath = "Assets/CampReadyXR/Prefabs/CommonGround.prefab";
    const string AssemblyScene = "Assets/CampReadyXR/Scenes/I02_Assembly.unity";

    internal static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Run ground setup in Edit Mode.");
        var scene = EditorSceneManager.OpenScene(CommonXRBaselineSetup.ScenePath);
        var floor = scene.GetRootGameObjects().SingleOrDefault(go => go.name == "Common Ground" || go.name == "CommonGround");
        if (floor == null)
        {
            var legacy = scene.GetRootGameObjects().Single(go => go.name == "Floor");
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(GroundPath);
            if (prefab == null)
            {
                var root = new GameObject("Common Ground");
                var slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
                slab.name = "Ground Surface";
                slab.transform.SetParent(root.transform, false);
                slab.transform.localPosition = legacy.transform.position;
                slab.transform.localScale = legacy.transform.localScale;
                slab.GetComponent<Renderer>().sharedMaterial = legacy.GetComponent<Renderer>().sharedMaterial;
                prefab = PrefabUtility.SaveAsPrefabAsset(root, GroundPath);
                UnityEngine.Object.DestroyImmediate(root);
            }

            floor = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            UnityEngine.Object.DestroyImmediate(legacy);
        }

        floor.name = "Common Ground";
        if (PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(floor) != GroundPath)
            throw new InvalidOperationException("T00 ground is not linked to the shared prefab.");
        var cube = scene.GetRootGameObjects().Single(go => go.name == "Grab Cube");
        var grab = cube.GetComponent<XRGrabInteractable>();
        var grounding = cube.GetComponent<GroundedGrabTransformer>();
        if (grounding == null) grounding = cube.AddComponent<GroundedGrabTransformer>();
        grounding.physicalBounds = cube.GetComponent<BoxCollider>();
        grounding.floor = floor.GetComponentInChildren<BoxCollider>();
        if (!grab.startingSingleGrabTransformers.Contains(grounding))
            grab.startingSingleGrabTransformers.Add(grounding);
        grab.movementType = XRBaseInteractable.MovementType.Kinematic;

        VerifyAssemblyReferences();
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save T00.");
        AssetDatabase.SaveAssets();
        Debug.Log("COMMON GROUND SETUP SAVED");
    }

    static void VerifyAssemblyReferences()
    {
        // Check the migration of serialized fields without running or saving Assembly.
        var scene = EditorSceneManager.OpenScene(AssemblyScene, OpenSceneMode.Additive);
        try
        {
            var grounded = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<AssemblyGroundGrab>(true)).ToArray();
            if (grounded.Length != 5 || grounded.Any(grab => grab.floor == null ||
                grab.physicalBounds == null || grab.grabTargets.Length == 0))
                throw new InvalidOperationException("An I02 ground reference did not survive extraction.");
            if (grounded.Count(grab => grab.groundInsertionSocket != null) != 1)
                throw new InvalidOperationException("Expected only the I02 stake to have a ground insertion exception.");
            Debug.Log("COMMON GROUND: I02 serialized grounding and stake exception verified");
        }
        finally { EditorSceneManager.CloseScene(scene, true); }
    }

    public static void ApplyForBatch() => Apply();
}


