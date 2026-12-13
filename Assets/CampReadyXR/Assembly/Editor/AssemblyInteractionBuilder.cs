using System;
using System.Linq;
using CampReadyXR.Assembly;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

public static partial class AssemblyFlowBuilder
{
    [MenuItem("CampReady XR/Set up I02 Interaction Improvements")]
    public static void BuildInteractionImprovements()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode first.");
        var scene = SceneManager.GetSceneByPath(ScenePath);
        if (!scene.isLoaded) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        var roots = scene.GetRootGameObjects();
        var manager = roots.Select(go => go.GetComponent<AssemblyManager>()).First(flow => flow != null);
        ImproveInteraction(manager, roots);
        AssetDatabase.SaveAssets();
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save I02.");
        Debug.Log("CAMPREADY_I02_INTERACTION_SAVED");
    }

    static void ImproveInteraction(AssemblyManager manager, GameObject[] roots)
    {
        if (manager.receiverPole != null) return;
        var floor = roots.Single(go => go.name == "Floor");
        var floorCollider = floor.GetComponent<BoxCollider>() ?? floor.AddComponent<BoxCollider>();
        floorCollider.enabled = true;
        floorCollider.isTrigger = false;

        var table = manager.poleStep.transform.Find("Assembly Workbench");
        if (table != null) UnityEngine.Object.DestroyImmediate(table.gameObject);
        var mat = Material("Ground Equipment Mat", new Color(.22f, .29f, .25f));
        Part(manager.poleStep.transform, "Ground Equipment Mat", PrimitiveType.Cube,
            new Vector3(1.38f, .004f, 1.77f), new Vector3(1.15f, .008f, .72f), mat);

        var module = manager.poleAssembly.transform;
        var a = module.Find("Tent Pole A");
        var b = module.Find("Tent Pole B (Fixed)");
        a.localPosition = new Vector3(1.12f, .0132f, 1.55f);
        b.localPosition = new Vector3(1.30f, .0132f, 1.91f);
        var arrow = module.Find("Insertion Direction Cue");
        var marker = module.Find("Green Success Marker");
        // The socket and direction cue travel with the receiver when it is lifted.
        // Leave the original prefab children in place and follow via an existing socket transform.
        var metal = AssetDatabase.LoadAssetAtPath<Material>(Root + "Materials/Rod.mat");
        var blue = AssetDatabase.LoadAssetAtPath<Material>(Root + "Materials/SocketHighlight.mat");
        arrow.gameObject.SetActive(false);
        var arrowPivot = Child(b, "Receiver Direction Cue", new Vector3(-.055f, .028f, 0));
        Part(arrowPivot, "Shaft", PrimitiveType.Cube, new Vector3(-.017f, 0, 0),
            new Vector3(.055f, .004f, .004f), blue);
        foreach (float sign in new[] { -1f, 1f })
            Part(arrowPivot, "Head", PrimitiveType.Cube, new Vector3(.010f, .007f * sign, 0),
                new Vector3(.021f, .004f, .004f), blue).localRotation = Quaternion.Euler(0, 0, -35f * sign);
        marker.localPosition = b.localPosition + Vector3.up * .06f;

        var receiverBody = b.gameObject.AddComponent<Rigidbody>();
        receiverBody.isKinematic = true;
        receiverBody.useGravity = false;
        var receiver = b.gameObject.AddComponent<XRGrabInteractable>();
        receiver.colliders.Clear();
        var receiverTarget = b.GetComponent<BoxCollider>();
        receiverTarget.center = Vector3.right * .24f;
        receiverTarget.size = new Vector3(.32f, .050f, .050f);
        receiver.colliders.Add(receiverTarget);
        receiver.attachTransform = Child(b, "Receiver Grip", Vector3.right * .27f);
        receiver.useDynamicAttach = true;
        manager.receiverPole = Ground(receiver, floorCollider, new Vector3(.20f, 0, 0),
            new Vector3(.40f, .0104f, .0104f));
        Ground(a.GetComponent<XRGrabInteractable>(), floorCollider, new Vector3(.02f, 0, 0),
            new Vector3(.44f, .0104f, .0104f));

        var handEnd = manager.bentPole.transform;
        foreach (Transform child in handEnd)
            if (child.name == "Segment" || child.name == "Joint") child.gameObject.SetActive(false);
        var tent = manager.transform.Find("Flat Inner Tent");
        var fixedEnd = Child(manager.raiseStep.transform, "Pinned Pole End",
            tent.position - Corner + Vector3.up * .016f);
        Ring(tent, "Fixed Pole Grommet", -Corner + Vector3.up * .015f, .014f, metal);
        var line = Child(manager.raiseStep.transform, "Continuous Tent Pole", Vector3.zero)
            .gameObject.AddComponent<LineRenderer>();
        line.sharedMaterial = metal;
        line.startWidth = line.endWidth = 2f * PoleRadius;
        line.useWorldSpace = true;
        line.generateLightingData = true;
        line.numCapVertices = 4;
        var anchored = line.gameObject.AddComponent<AnchoredAssemblyPole>();
        anchored.fixedEnd = fixedEnd;
        anchored.movingEnd = handEnd;
        Ground(manager.bentPole, floorCollider, Vector3.up * .013f, new Vector3(.010f, .026f, .010f));

        var stake = Ground(manager.stake, floorCollider, new Vector3(-.0075f, -.08625f, 0),
            new Vector3(.020f, .1775f, .005f));
        stake.groundInsertionSocket = manager.stakeSocket;
        Ground(manager.rainflyBuckle, floorCollider, new Vector3(.016f, 0, 0),
            new Vector3(.052f, .006f, .020f));

        foreach (var component in module.GetComponentsInChildren<Component>(true))
            if (component != null && PrefabUtility.IsPartOfPrefabInstance(component))
                PrefabUtility.RecordPrefabInstancePropertyModifications(component);
        PrefabUtility.RecordPrefabInstancePropertyModifications(arrow.gameObject);

        var simulator = roots.Where(go => go != null).Select(go => go.GetComponentInChildren<XRDeviceSimulator>(true))
            .First(component => component != null);
        var rig = roots.Where(go => go != null).Select(go => go.GetComponent<XROrigin>()).First(origin => origin != null);
        var comfort = simulator.gameObject.AddComponent<AssemblySimulatorComfort>();
        comfort.simulator = simulator;
        comfort.rigRoot = rig.transform;
        comfort.head = rig.Camera.transform;
    }

    static AssemblyGroundGrab Ground(XRGrabInteractable grab, Collider floor,
        Vector3 center, Vector3 dimensions)
    {
        var targets = grab.colliders.ToArray();
        if (targets.Length == 0)
            targets = grab.GetComponents<Collider>().Where(collider => !collider.isTrigger).ToArray();
        grab.colliders.Clear();
        grab.colliders.AddRange(targets);
        // Keep the grab areas useful to both direct and ray interactors.
        foreach (var collider in targets) collider.isTrigger = false;
        var bounds = grab.gameObject.AddComponent<BoxCollider>();
        bounds.center = center;
        bounds.size = dimensions;
        grab.GetComponent<Rigidbody>().isKinematic = true;
        grab.GetComponent<Rigidbody>().useGravity = false;
        grab.movementType = XRBaseInteractable.MovementType.Kinematic;
        grab.throwOnDetach = false;
        var grounded = grab.gameObject.AddComponent<AssemblyGroundGrab>();
        grounded.floor = floor;
        grounded.physicalBounds = bounds;
        grounded.grabTargets = targets;
        grab.startingSingleGrabTransformers.Add(grounded);
        return grounded;
    }
}

