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
    [MenuItem("CampReady XR/Set up I02 Smart Reset and Socket Tolerances")]
    public static void BuildSmartResetAndSockets()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode first.");
        var scene = SceneManager.GetSceneByPath(ScenePath);
        if (!scene.isLoaded) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        var roots = scene.GetRootGameObjects();
        var flow = roots.Select(go => go.GetComponent<AssemblyManager>()).First(manager => manager != null);
        ConfigureSmartResetAndSockets(flow, roots);
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save I02.");
        Debug.Log("CAMPREADY_I02_SMART_RESET_SAVED");
    }

    static void ConfigureSmartResetAndSockets(AssemblyManager flow, GameObject[] roots)
    {
        if (flow.stakeSocket.GetComponent<AssemblySocketTarget>() != null) return;
        var tent = flow.transform.Find("Flat Inner Tent").Find("Bound Floor").GetComponent<Renderer>();
        var mat = flow.poleStep.transform.Find("Ground Equipment Mat").GetComponent<Renderer>();
        var comfort = roots.Where(go => go != null)
            .Select(go => go.GetComponentInChildren<AssemblySimulatorComfort>(true))
            .First(component => component != null);
        comfort.flow = flow;
        comfort.floor = roots.Single(go => go != null && go.name == "Floor").GetComponent<Collider>();
        comfort.tentFootprint = tent;
        comfort.equipmentMat = mat;

        Vector3 min = tent.bounds.min;
        Vector3 max = tent.bounds.max;
        float center = tent.bounds.center.x;
        const float gap = .34f;
        comfort.safePoints = new[] {
            new Vector3(min.x - gap, 0, min.z - gap), new Vector3(max.x + gap, 0, min.z - gap),
            new Vector3(min.x - gap, 0, max.z + gap), new Vector3(max.x + gap, 0, max.z + gap),
            new Vector3(mat.bounds.center.x, 0, mat.bounds.min.z - gap),
            new Vector3(center, 0, min.z - .48f)
        };
        comfort.safeStepMasks = new[] { 13, 13, 13, 13, 2, 15 };

        var tip = Child(flow.stake.transform, "Stake Insertion Tip", Vector3.down * .175f);
        var entry = Child(flow.stakeSocket.transform, "Ground Entry", Vector3.down * .0175f);
        ConfigureSocket(flow.stakeSocket, flow.stake, tip, entry, .075f, 50f, true,
            flow.stakeStep.transform.Find("Blue Stake Target").GetComponent<Renderer>());

        var pole = flow.poleAssembly.transform.Find("Tent Pole A").GetComponent<XRGrabInteractable>();
        var receiver = flow.receiverPole.transform;
        var poleGuides = receiver.Find("Receiver Direction Cue").GetComponentsInChildren<Renderer>(true)
            .Concat(new[] { receiver.Find("Socket Rim Highlight").GetComponent<Renderer>() }).ToArray();
        ConfigureSocket(flow.poleSocket, pole, pole.transform.Find("Male Shoulder"),
            receiver, .058f, 55f, false, poleGuides);
        ConfigureSocket(flow.raiseSocket, flow.bentPole, flow.bentPole.attachTransform,
            flow.raiseSocket.transform, .095f, 65f, false,
            flow.raiseStep.transform.Find("Blue Pole Insertion Target").GetComponent<Renderer>());
        ConfigureSocket(flow.rainflySocket, flow.rainflyBuckle, flow.rainflyBuckle.attachTransform,
            flow.rainflySocket.transform, .075f, 75f, false,
            flow.rainflyStep.transform.Find("Blue Buckle Target").GetComponent<Renderer>());
    }

    static void ConfigureSocket(XRSocketInteractor socket, XRGrabInteractable part, Transform connector,
        Transform target, float radius, float angle, bool vertical, params Renderer[] guides)
    {
        var zone = socket.gameObject.AddComponent<AssemblySocketTarget>();
        zone.part = part;
        zone.connector = connector;
        zone.target = target;
        zone.partAxis = part.transform;
        zone.alignVertical = vertical;
        zone.radius = radius;
        zone.maxAngle = angle;
        zone.guides = guides;

        // The trigger discovers candidates. The actual tolerance is the spherical connector test.
        var trigger = socket.GetComponent<SphereCollider>();
        trigger.radius = Mathf.Max(trigger.radius, radius + .035f);
        if (socket is SleeveSocketInteractor)
        {
            var fields = new SerializedObject(socket);
            fields.FindProperty("maxShoulderDistance").floatValue = radius;
            fields.FindProperty("maxAxisAngle").floatValue = angle;
            fields.ApplyModifiedPropertiesWithoutUndo();
        }
        if (PrefabUtility.IsPartOfPrefabInstance(trigger))
            PrefabUtility.RecordPrefabInstancePropertyModifications(trigger);
    }
}
