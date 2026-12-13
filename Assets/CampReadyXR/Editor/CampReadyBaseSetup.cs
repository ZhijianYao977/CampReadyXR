using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEditor.XR.OpenXR;
using UnityEditor.XR.OpenXR.Features;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;
using UnityEngine.XR.OpenXR.Features.Interactions;
using UnityEngine.XR.OpenXR.Features.MetaQuestSupport;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.UI;

public static class CampReadyBaseSetup
{
    const string Root = "Assets/CampReadyXR";
    const string ScenePath = Root + "/Scenes/T00_XR_Base_Test.unity";
    const string PrefabPath = Root + "/Prefabs/CommonXROrigin.prefab";
    const string SampleRoot = "Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs";

    public static void Configure()
    {
        EnsureFolders();
        ConfigureUrp();
        ConfigureAndroid();
        ConfigureOpenXR();
        CreateScene();
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("CAMPREADY_SETUP_COMPLETE");
    }

    static void EnsureFolders()
    {
        foreach (var folder in new[] {"Scenes", "Prefabs", "Settings"})
        {
            if (!AssetDatabase.IsValidFolder(Root))
                AssetDatabase.CreateFolder("Assets", "CampReadyXR");
            if (!AssetDatabase.IsValidFolder(Root + "/" + folder))
                AssetDatabase.CreateFolder(Root, folder);
        }
        if (!AssetDatabase.IsValidFolder("Assets/XR"))
            AssetDatabase.CreateFolder("Assets", "XR");
        if (!AssetDatabase.IsValidFolder("Assets/XR/Settings"))
            AssetDatabase.CreateFolder("Assets/XR", "Settings");
    }

    static void ConfigureUrp()
    {
        const string rendererPath = Root + "/Settings/UniversalRenderer.asset";
        const string pipelinePath = Root + "/Settings/CampReadyURP.asset";
        var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
        if (renderer == null)
        {
            renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer, rendererPath);
        }
        var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);
        if (pipeline == null)
        {
            pipeline = UniversalRenderPipelineAsset.Create(renderer);
            AssetDatabase.CreateAsset(pipeline, pipelinePath);
        }
        GraphicsSettings.renderPipelineAsset = pipeline;
        QualitySettings.renderPipeline = pipeline;
        PlayerSettings.colorSpace = ColorSpace.Linear;
    }

    static void ConfigureAndroid()
    {
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.campready.xr");
        PlayerSettings.productName = "CampReady XR";
        PlayerSettings.companyName = "CampReadyXR";
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.MTRendering = true;
    }

    static void ConfigureOpenXR()
    {
        XRGeneralSettingsPerBuildTarget perTarget;
        if (!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out perTarget) || perTarget == null)
        {
            perTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            AssetDatabase.CreateAsset(perTarget, "Assets/XR/Settings/XRGeneralSettingsPerBuildTarget.asset");
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, perTarget, true);
        }
        if (perTarget.ManagerSettingsForBuildTarget(BuildTargetGroup.Android) == null)
            perTarget.CreateDefaultManagerSettingsForBuildTarget(BuildTargetGroup.Android);
        var manager = perTarget.ManagerSettingsForBuildTarget(BuildTargetGroup.Android);
        manager.automaticLoading = true;
        manager.automaticRunning = true;
        if (!XRPackageMetadataStore.AssignLoader(manager, "UnityEngine.XR.OpenXR.OpenXRLoader", BuildTargetGroup.Android))
            throw new Exception("OpenXR loader assignment failed");
        FeatureHelpers.RefreshFeatures(BuildTargetGroup.Android);
        var openXR = OpenXRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup.Android);
        if (openXR == null)
            throw new Exception("Android OpenXR settings missing");
        var quest = openXR.GetFeature<MetaQuestFeature>();
        var controllers = openXR.GetFeature<OculusTouchControllerProfile>();
        if (quest == null || controllers == null)
            throw new Exception("Meta Quest or Oculus Touch OpenXR feature missing");
        quest.enabled = true;
        controllers.enabled = true;
        EditorUtility.SetDirty(openXR);
        EditorUtility.SetDirty(perTarget);
    }

    static void CreateScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var setupPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SampleRoot + "/XR Interaction Setup.prefab");
        var originPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SampleRoot + "/XR Origin (XR Rig).prefab");
        if (setupPrefab == null || originPrefab == null)
            throw new Exception("XRI Starter Assets prefabs missing");
        var setup = (GameObject)PrefabUtility.InstantiatePrefab(setupPrefab);
        setup.name = "XR Interaction Setup";
        var origin = (GameObject)PrefabUtility.InstantiatePrefab(originPrefab);
        origin.name = "Common XR Origin";
        PrefabUtility.UnpackPrefabInstance(origin, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        PrefabUtility.SaveAsPrefabAsset(origin, PrefabPath);
        UnityEngine.Object.DestroyImmediate(origin);
        origin = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath));
        origin.name = "Common XR Origin";

        var lightObject = new GameObject("Directional Light");
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.0f;
        lightObject.transform.rotation = Quaternion.Euler(50, -30, 0);

        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Floor";
        floor.transform.position = new Vector3(0, -0.05f, 0);
        floor.transform.localScale = new Vector3(6, 0.1f, 6);
        floor.GetComponent<Renderer>().sharedMaterial = MakeMaterial("Floor", new Color(.3f, .35f, .38f));

        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Grab Cube";
        cube.transform.position = new Vector3(-.4f, 1.1f, 1.25f);
        cube.transform.localScale = Vector3.one * .25f;
        cube.GetComponent<Renderer>().sharedMaterial = MakeMaterial("GrabCube", new Color(.95f, .55f, .1f));
        cube.AddComponent<Rigidbody>();
        cube.AddComponent<XRGrabInteractable>();

        var canvasObject = new GameObject("World Space UI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(TrackedDeviceGraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        var canvasRect = canvasObject.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(420, 220);
        canvasRect.position = new Vector3(.5f, 1.5f, 1.8f);
        canvasRect.localScale = Vector3.one * .002f;
        CreateText(canvasRect, "Instruction", "Grip: grab cube   |   Trigger: click", new Vector2(0, 60), new Vector2(400, 50), 22);
        var buttonObject = new GameObject("Test Button", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(canvasRect, false);
        var buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.sizeDelta = new Vector2(250, 70);
        buttonRect.anchoredPosition = new Vector2(0, -10);
        buttonObject.GetComponent<Image>().color = new Color(.15f, .45f, .8f);
        CreateText(buttonRect, "Label", "Click with ray", Vector2.zero, new Vector2(240, 60), 26);
        var feedback = CreateText(canvasRect, "Feedback", "Button clicked", new Vector2(0, -80), new Vector2(400, 40), 22);
        UnityEventTools.AddBoolPersistentListener(buttonObject.GetComponent<Button>().onClick, feedback.gameObject.SetActive, true);
        feedback.gameObject.SetActive(false);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
    }

    static Material MakeMaterial(string name, Color color)
    {
        var path = Root + "/Settings/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new Exception("URP Lit shader missing");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        return material;
    }

    static Text CreateText(Transform parent, string name, string content, Vector2 position, Vector2 size, int fontSize)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(Text));
        obj.transform.SetParent(parent, false);
        var rect = obj.GetComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        var text = obj.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = content;
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        return text;
    }

    public static void Validate()
    {
        var issues = new List<OpenXRFeature.ValidationRule>();
        OpenXRProjectValidation.GetCurrentValidationIssues(issues, BuildTargetGroup.Android);
        foreach (var issue in issues)
            Debug.Log("CAMPREADY_XR_VALIDATION: " + (issue.error ? "ERROR" : "WARNING") + ": " + issue.message);
        Debug.Log("CAMPREADY_XR_VALIDATION_COUNT=" + issues.Count);
    }
    public static void InspectScene()
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var origin = GameObject.Find("Common XR Origin");
        var cube = GameObject.Find("Grab Cube");
        var floor = GameObject.Find("Floor");
        var ui = GameObject.Find("World Space UI");
        var setup = GameObject.Find("XR Interaction Setup");
        if (origin == null || cube == null || floor == null || ui == null || setup == null)
            throw new Exception("T00 required objects missing");
        var controllerCount = UnityEngine.Object.FindObjectsOfType<ActionBasedController>(true).Length;
        var rayCount = UnityEngine.Object.FindObjectsOfType<XRRayInteractor>(true).Length;
        var button = ui.GetComponentInChildren<Button>(true);
        if (controllerCount < 2 || rayCount < 2 || cube.GetComponent<XRGrabInteractable>() == null ||
            cube.GetComponent<Rigidbody>() == null || ui.GetComponent<TrackedDeviceGraphicRaycaster>() == null ||
            ui.GetComponent<Canvas>().renderMode != RenderMode.WorldSpace || button == null ||
            button.onClick.GetPersistentEventCount() < 1 ||
            AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) == null)
            throw new Exception("T00 controller, grab, UI, feedback, or prefab wiring incomplete");
        Debug.Log("CAMPREADY_SCENE_INSPECTION_PASS controllers=" + controllerCount + " rays=" + rayCount);
        Validate();
    }
    public static void BuildApk()
    {
        const string output = @"E:\Codex\Builds\CampReadyXR_T00.apk";
        var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { ScenePath },
            locationPathName = output,
            target = BuildTarget.Android,
            options = BuildOptions.None
        });
        Debug.Log("CAMPREADY_BUILD_RESULT=" + result.summary.result + "; path=" + output + "; errors=" + result.summary.totalErrors);
        if (result.summary.result != BuildResult.Succeeded)
            throw new Exception("Android APK build failed");
    }
}






