using System;
using System.Linq;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public static class CommonXRBaselineSetup
{
    internal const string ScenePath = "Assets/CampReadyXR/Common/Scenes/T00_XR_Base_Test.unity";
    internal const string RigPath = "Assets/CampReadyXR/Common/Prefabs/CommonXROrigin.prefab";
    internal const string SampleRoot = "Assets/Samples/XR Interaction Toolkit/2.5.4/";
    internal const string ActionsPath = "Assets/CampReadyXR/Common/Input/XRI Default Input Actions.inputactions";
    const string SimulatorPath = SampleRoot + "XR Device Simulator/XR Device Simulator.prefab";
    const string InteractionLayersPath = "Assets/XRI/Settings/Resources/InteractionLayerSettings.asset";
    internal const int TeleportMask = unchecked((int)0x80000000);

    public static void Apply()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);
        var rig = PrefabUtility.LoadPrefabContents(RigPath);
        try
        {
            rig.GetComponent<XROrigin>().RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Floor;
            rig.GetComponent<CharacterController>().minMoveDistance = 0f;
            PrefabUtility.SaveAsPrefabAsset(rig, RigPath);
        }
        finally { PrefabUtility.UnloadPrefabContents(rig); }

        var layerAsset = AssetDatabase.LoadMainAssetAtPath(InteractionLayersPath);
        var layers = new SerializedObject(layerAsset);
        var teleportLayer = layers.FindProperty("m_LayerNames").GetArrayElementAtIndex(31);
        if (!string.IsNullOrEmpty(teleportLayer.stringValue) && teleportLayer.stringValue != "Teleport")
            throw new InvalidOperationException("The rig's teleport interaction layer is already named " + teleportLayer.stringValue);
        teleportLayer.stringValue = "Teleport";
        layers.ApplyModifiedPropertiesWithoutUndo();

        if (!scene.GetRootGameObjects().Any(go => go.name == "XR Device Simulator (Editor Only)"))
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(SimulatorPath);
            var simulator = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            simulator.name = "XR Device Simulator (Editor Only)";
            simulator.tag = "EditorOnly";
        }

        // Limit teleportation to a marked area rather than turning all geometry into a destination.
        if (!scene.GetRootGameObjects().Any(go => go.name == "Teleport Test Area"))
        {
            var pad = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pad.name = "Teleport Test Area";
            pad.transform.position = new Vector3(.85f, -.012f, 2.25f);
            pad.transform.localScale = new Vector3(.85f, .036f, .85f);
            pad.GetComponent<Renderer>().sharedMaterial =
                AssetDatabase.LoadAssetAtPath<Material>("Assets/CampReadyXR/Common/Settings/GrabCube.mat");
            var area = pad.AddComponent<TeleportationArea>();
            InteractionLayerMask mask = new InteractionLayerMask();
            mask.value = TeleportMask;
            area.interactionLayers = mask;
            area.teleportTrigger = BaseTeleportationInteractable.TeleportTrigger.OnSelectExited;
        }

        AssetDatabase.SaveAssets();
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save T00.");
        Debug.Log("COMMON XR V1.0 SETUP SAVED");
    }
}

