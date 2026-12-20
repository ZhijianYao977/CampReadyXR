using System;
using System.Linq;
using CampReadyXR.Assembly;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

public static class IntegrationLayoutCheck
{
    [MenuItem("CampReady XR/Verify Module Scene Wiring")]
    public static void Verify()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Verify module wiring in Edit Mode.");
        var modules = new[] { "I01_ChooseTent", "I02_Assembly", "I03_Manipulation", "I04_Environment", "I05_SpaceBoundary" };
        foreach (var module in modules)
        {
            var path = "Assets/CampReadyXR/Modules/" + module;
            Require(AssetDatabase.IsValidFolder(path), "Missing module folder: " + path);
            Require(AssetDatabase.LoadMainAssetAtPath(path + "/README.md") != null, "Missing module README: " + path);
        }

        var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(CommonXRBaselineSetup.ActionsPath);
        Require(actions != null, "Common input asset did not load.");

        var common = new[] {
            CommonXRBaselineSetup.ScenePath, CommonXRBaselineSetup.RigPath, CommonGroundSetup.GroundPath,
            "Assets/CampReadyXR/Common/Prefabs/XR Interaction Setup.prefab"
        };
        foreach (var path in common)
        {
            Require(AssetDatabase.LoadMainAssetAtPath(path) != null, "Missing " + path);
            Require(!AssetDatabase.GetDependencies(path, true).Any(asset =>
                asset.StartsWith("Assets/CampReadyXR/Modules/", StringComparison.Ordinal)),
                "Common XR references a module: " + path);
        }

        Require(EditorBuildSettings.scenes.Any(scene =>
            scene.path == CommonXRBaselineSetup.ScenePath && scene.enabled), "T00 Build Settings path needs updating.");
        RequireMenu(typeof(CommonXRSimulatorRegression), nameof(CommonXRSimulatorRegression.Start));
        RequireMenu(typeof(CommonXRSimulatorRegression), nameof(CommonXRSimulatorRegression.StartGround));
        RequireMenu(typeof(AssemblySimulatorRegression), nameof(AssemblySimulatorRegression.Start));
        CheckScene(CommonXRBaselineSetup.ScenePath, actions, false);
        CheckScene(AssemblySimulatorRegression.ScenePath, actions, true);
        Debug.Log("CAMPREADY_MODULE_LAYOUT_OK: Five module folders and READMEs, Common dependencies, T00 and I02 scene wiring, simulator and test menus.");
    }

    static void CheckScene(string path, InputActionAsset actions, bool assembly)
    {
        Require(AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null, "Missing scene " + path);
        var scene = SceneManager.GetSceneByPath(path);
        bool openedForCheck = !scene.isLoaded;
        if (openedForCheck) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
        try
        {
            var roots = scene.GetRootGameObjects();
            var objects = roots.SelectMany(root => root.GetComponentsInChildren<Transform>(true));
            foreach (var item in objects)
                Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(item.gameObject) == 0,
                    "Missing script on " + item.name + " in " + path);
            Require(roots.Sum(root => root.GetComponentsInChildren<XROrigin>(false).Count(rig => rig.enabled)) == 1,
                "Expected one active rig in " + path);
            Require(roots.Sum(root => root.GetComponentsInChildren<XRInteractionManager>(false)
                .Count(manager => manager.enabled)) == 1, "Expected one active interaction manager in " + path);
            Require(roots.SelectMany(root => root.GetComponentsInChildren<InputActionManager>(false))
                .Any(manager => manager.actionAssets.Contains(actions)), "Shared actions not assigned in " + path);
            Require(roots.SelectMany(root => root.GetComponentsInChildren<XRDeviceSimulator>(false))
                .Any(simulator => simulator.transform.root.CompareTag("EditorOnly")), "Missing EditorOnly simulator in " + path);

            if (assembly)
            {
                var flow = roots.SelectMany(root => root.GetComponentsInChildren<AssemblyManager>(true)).Single();
                Require(flow.stakeSocket != null && flow.poleSocket != null && flow.raiseSocket != null &&
                    flow.rainflySocket != null && flow.poleAssembly != null, "I02 step references are incomplete.");
                var grounded = roots.SelectMany(root => root.GetComponentsInChildren<AssemblyGroundGrab>(true)).ToArray();
                Require(grounded.Length == 5 && grounded.All(part => part.floor != null &&
                    part.physicalBounds != null && part.grabTargets.Length != 0) &&
                    grounded.Count(part => part.groundInsertionSocket != null) == 1,
                    "I02 ground or stake references are incomplete.");
            }
        }
        finally
        {
            if (openedForCheck) EditorSceneManager.CloseScene(scene, true);
        }
    }

    static void RequireMenu(Type type, string method)
    {
        Require(Attribute.IsDefined(type.GetMethod(method), typeof(MenuItem)), "Missing test menu: " + type.Name);
    }

    static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
