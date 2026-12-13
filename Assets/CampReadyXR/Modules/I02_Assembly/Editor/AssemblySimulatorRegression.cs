using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using CampReadyXR.Assembly;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

[InitializeOnLoad]
public static class AssemblySimulatorRegression
{
    internal const string ScenePath = "Assets/CampReadyXR/Modules/I02_Assembly/Scenes/I02_Assembly.unity";
    const string Pending = "CampReady.AssemblySimulatorRegression";
    static System.Collections.Generic.Stack<IEnumerator> run;
    static Keyboard keyboard;
    static Mouse mouse;
    static InputSettings previousSettings;
    static XRDeviceSimulator simulator;
    static ActionBasedController controller;
    static XRDirectInteractor hand;
    static XRRayInteractor ray;
    static AssemblyManager flow;
    static Vector3 bentStart;
    static Vector3 buckleStart;
    static readonly FieldInfo RightState = typeof(XRDeviceSimulator).GetField(
        "m_RightControllerState", BindingFlags.Instance | BindingFlags.NonPublic);

    static AssemblySimulatorRegression()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("CampReady XR/Test I02 in XR Device Simulator")]
    public static void Start()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Run the simulator regression from Edit Mode.");
        EditorSceneManager.OpenScene(ScenePath);
        SessionState.SetBool(Pending, true);
        EditorApplication.EnterPlaymode();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PrepareSimulatorInput()
    {
        if (!SessionState.GetBool(Pending, false)) return;
        previousSettings = InputSystem.settings;
        var settings = UnityEngine.Object.Instantiate(previousSettings);
        settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        InputSystem.settings = settings;
        keyboard = InputSystem.AddDevice<Keyboard>();
        mouse = InputSystem.AddDevice<Mouse>();
    }

    static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Pending, false)) return;
        SessionState.EraseBool(Pending);
        run = new System.Collections.Generic.Stack<IEnumerator>();
        run.Push(Verify());
        EditorApplication.update += Tick;
    }

    static void Tick()
    {
        try
        {
            while (EditorApplication.isPlaying && run.Count != 0)
            {
                var current = run.Peek();
                if (!current.MoveNext()) { run.Pop(); continue; }
                if (current.Current is IEnumerator nested) { run.Push(nested); continue; }
                return;
            }
            End(0);
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            End(1);
        }
    }

    static void End(int exitCode)
    {
        EditorApplication.update -= Tick;
        if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
        if (mouse != null && mouse.added) InputSystem.RemoveDevice(mouse);
        if (previousSettings != null) InputSystem.settings = previousSettings;
        if (Application.isBatchMode) EditorApplication.Exit(exitCode);
        else EditorApplication.ExitPlaymode();
    }

    static IEnumerator Verify()
    {
        flow = UnityEngine.Object.FindObjectOfType<AssemblyManager>();
        simulator = UnityEngine.Object.FindObjectOfType<XRDeviceSimulator>();
        Require(flow != null && simulator != null, "Assembly flow and device simulator are active");
        controller = UnityEngine.Object.FindObjectsOfType<ActionBasedController>(true)
            .First(c => c.name == "Right Controller");
        hand = controller.GetComponentInChildren<XRDirectInteractor>(true);
        ray = controller.GetComponentInChildren<XRRayInteractor>(true);
        Require(keyboard != null && mouse != null, "Simulator input devices initialized before scene startup");
        Require(flow.bentPole != null && flow.raiseSocket != null, "Raise the Tent is wired");
        Require(flow.rainflyBuckle != null && flow.rainflySocket != null, "Attach the Rainfly is wired");
        bentStart = flow.bentPole.transform.localPosition;
        buckleStart = flow.rainflyBuckle.transform.localPosition;
        var stakeStart = flow.stake.transform.localPosition;
        yield return VerifySimulatorComfort();
        var pole = flow.poleAssembly.transform.Find("Tent Pole A").GetComponent<XRGrabInteractable>();
        var poleStart = pole.transform.localPosition;
        yield return Frames(.20f);
        Keys(Key.Y);
        yield return Frames(.12f);
        Keys();
        yield return Frames(.12f);

        yield return Grab(flow.stake);
        yield return MoveHeld(flow.stake.transform, flow.stakeSocket.transform.position + Vector3.up * .159f);
        yield return Until(() => IsSocketReady(flow.stakeSocket), "Stake target turns green while the stake is held");
        Keys(Key.G, Key.F9);
        yield return Frames(.20f);
        Keys();
        yield return Frames(.24f);
        Require(!flow.finishedStakes.activeSelf && !flow.stakeSocket.hasSelection &&
            flow.CurrentStep == 0 && Vector3.Distance(stakeStart, flow.stake.transform.localPosition) < .003f,
            "F9 returns a held stake without snapping or changing the step");
        yield return Grab(flow.stake);
        yield return Reset(stakeStart, pole, poleStart, "Step 1 while holding stake");
        yield return Stake();
        yield return Reset(stakeStart, pole, poleStart, "Step 1 during success delay");
        yield return Frames(1.3f);
        Require(flow.stakeStep.activeSelf && flow.progress.text == "STEP 1 / 4", "Reset cancels pending automatic advance");
        yield return Stake();
        yield return Until(() => flow.poleStep.activeSelf, "Step 1 automatically advances");
        var receiver = flow.receiverPole.GetComponent<XRGrabInteractable>();
        yield return Grab(receiver);
        float startHeight = flow.poleSocket.transform.position.y;
        yield return MoveHeld(receiver.transform, receiver.transform.position + Vector3.up * .80f);
        Require(flow.poleSocket.transform.position.y > startHeight + .60f, "Receiver socket follows the short pole to working height");
        Keys();
        yield return Frames(.20f);
        yield return VerifyShortPoleRayGrab(pole);
        yield return Reset(stakeStart, pole, poleStart, "Step 2 while holding pole");
        yield return Stake();
        yield return Until(() => flow.poleStep.activeSelf, "Step 2 reopens after Reset");
        yield return Pole(pole);
        yield return Reset(stakeStart, pole, poleStart, "Step 2 during success delay");
        yield return Stake();
        yield return Until(() => flow.poleStep.activeSelf, "Step 2 opens on replay");
        yield return Pole(pole);
        yield return Until(() => flow.raiseStep.activeSelf, "Step 2 automatically advances");
        Require(flow.progress.text == "STEP 3 / 4" && flow.flatFabric.activeSelf &&
            !flow.raisedTent.activeSelf && !flow.straightPole.activeSelf &&
            flow.finishedStakes.activeSelf && flow.finishedPoles.activeSelf, "Step 3 presents one bent and one straight pole");
        yield return Grab(flow.bentPole);
        yield return Reset(stakeStart, pole, poleStart, "Step 3 while holding the bent pole");
        yield return ReachRaiseStep(pole);
        yield return Raise();
        yield return Reset(stakeStart, pole, poleStart, "Step 3 during success delay");
        yield return Frames(1.3f);
        Require(flow.stakeStep.activeSelf && !flow.rainflyStep.activeSelf, "Reset cancels Step 3 automatic advance");
        yield return ReachRaiseStep(pole);
        yield return Raise();
        yield return Until(() => flow.rainflyStep.activeSelf, "Step 3 automatically advances");
        Require(flow.progress.text == "STEP 4 / 4" && flow.raisedTent.activeSelf &&
            !flow.raiseStep.activeSelf && !flow.flatFabric.activeSelf && !flow.installedRainfly.activeSelf,
            "Step 4 presents the raised inner tent and loose buckle");
        yield return Grab(flow.rainflyBuckle);
        yield return Reset(stakeStart, pole, poleStart, "Step 4 while holding the buckle");
        yield return ReachRaiseStep(pole);
        yield return Raise();
        yield return Until(() => flow.rainflyStep.activeSelf, "Step 4 reopens after Reset");
        yield return Grab(flow.rainflyBuckle);
        yield return MoveHeld(flow.rainflyBuckle.transform, flow.rainflySocket.transform.position + Vector3.right * .24f);
        Keys();
        yield return Frames(.22f);
        Require(flow.rainflyStep.activeSelf && !flow.installedRainfly.activeSelf &&
            !flow.rainflySocket.hasSelection, "Releasing the buckle away from the socket does not complete assembly");
        yield return Grab(flow.rainflyBuckle);
        yield return MoveHeld(flow.rainflyBuckle.transform, flow.rainflySocket.transform.position);
        yield return Until(() => IsSocketReady(flow.rainflySocket), "Step 4 preview is green before release");
        Keys();
        yield return Until(() => flow.installedRainfly.activeSelf, "Buckle release attaches the full rainfly");
        yield return Frames(1.6f);
        Require(flow.progress.text == "STEP 4 / 4" && flow.raisedTent.activeSelf && flow.installedRainfly.activeSelf &&
            !flow.rainflyStep.activeSelf && IsGreen() && flow.hint.text == "Tent Assembly Complete",
            "Green Tent Assembly Complete persists after attaching the rainfly");
        Keys(Key.F9);
        yield return Frames(.18f);
        Keys();
        Require(flow.finishedStakes.activeSelf && flow.raisedTent.activeSelf && flow.installedRainfly.activeSelf &&
            flow.CurrentStep == 3 && flow.hint.text == "Tent Assembly Complete", "F9 preserves installed parts and completion");
        yield return ClickReset();
        Require(flow.stakeStep.activeSelf && !flow.finishedStakes.activeSelf && !flow.finishedPoles.activeSelf &&
            !flow.raiseStep.activeSelf && !flow.rainflyStep.activeSelf && flow.flatFabric.activeSelf &&
            !flow.raisedTent.activeSelf && !flow.installedRainfly.activeSelf && !IsGreen() &&
            Vector3.Distance(buckleStart, flow.rainflyBuckle.transform.localPosition) < .002f &&
            flow.progress.text == "STEP 1 / 4", "Controller ray Reset clears completed assembly");
        Debug.Log("I02 SIMULATOR REGRESSION PASSED");
    }

    static IEnumerator ReachRaiseStep(XRGrabInteractable pole)
    {
        yield return Stake();
        yield return Until(() => flow.poleStep.activeSelf, "Reach Step 2 again");
        yield return Pole(pole);
        yield return Until(() => flow.raiseStep.activeSelf, "Reach Step 3 again");
    }

    static IEnumerator Raise()
    {
        yield return Grab(flow.bentPole);
        var curve = flow.raiseStep.GetComponentInChildren<AnchoredAssemblyPole>();
        Vector3 anchor = curve.fixedEnd.position;
        yield return MoveHeld(flow.bentPole.attachTransform, flow.raiseSocket.transform.position + Vector3.up * .20f);
        Require(Vector3.Distance(anchor, curve.rod.GetPosition(0)) < .001f &&
            Vector3.Distance(curve.rod.GetPosition(curve.rod.positionCount - 1), flow.bentPole.transform.position) < .002f &&
            curve.rod.positionCount >= 32, "Step 3 pole stays pinned and bend follows the moving end");
        yield return MoveHeld(flow.bentPole.attachTransform, flow.raiseSocket.transform.position);
        yield return Until(() => IsSocketReady(flow.raiseSocket), "Step 3 preview is green before release");
        Keys();
        yield return Until(() => flow.raisedTent.activeSelf, "Bent pole release seats in corner grommet");
        Require(IsGreen() && flow.hint.text == "Inner tent raised" && !flow.rainflyStep.activeSelf &&
            !flow.flatFabric.activeSelf && !flow.finishedPoles.activeSelf && !flow.raiseStep.activeSelf,
            "Raised inner tent replaces flat fabric and gives green feedback");
    }

    static IEnumerator VerifySimulatorComfort()
    {
        var comfort = simulator.GetComponent<AssemblySimulatorComfort>();
        Require(comfort != null, "I02 simulator comfort controls are installed");
        var root = comfort.rigRoot;
        var start = root.position;
        yield return Frames(.20f);
        Vector3 left = ReadDevicePosition("m_LeftControllerState");
        Vector3 right = ReadDevicePosition("m_RightControllerState");
        Require(right.x - left.x > .43f && right.y < -.24f, "Hands begin separated and below the headset");
        Keys(Key.UpArrow, Key.PageUp);
        yield return Frames(.25f);
        Keys();
        yield return Frames(.12f);
        Require(root.position.z > start.z + .08f && root.position.y > start.y + .08f &&
            Vector3.Distance(left, ReadDevicePosition("m_LeftControllerState")) < .001f &&
            Vector3.Distance(right, ReadDevicePosition("m_RightControllerState")) < .001f,
            "Whole-rig movement preserves tracked device offsets");
        SetPose(new Vector3(1f, 1f, 1f), Quaternion.Euler(10f, 30f, 5f));
        yield return Frames(.12f);
        Keys(Key.F8);
        yield return Frames(.12f);
        Keys();
        Require(Vector3.Distance(right, ReadDevicePosition("m_RightControllerState")) < .003f &&
            flow.progress.text == "STEP 1 / 4", "F8 restores simulator relative poses without resetting assembly");
        root.position = start;
        yield return Frames(.15f);
        Vector3 valid = comfort.head.position;
        root.position += Vector3.up * .80f;
        Keys(Key.F9);
        yield return Frames(.18f);
        Keys();
        var corrected = comfort.head.position;
        var target = flow.CurrentSocket.GetComponent<AssemblySocketTarget>().target.position;
        Require(Vector2.Distance(new Vector2(valid.x, valid.z), new Vector2(corrected.x, corrected.z)) < .015f &&
            Mathf.Abs(corrected.y - (comfort.floor.bounds.max.y + 1.63f)) < .025f &&
            Vector3.Angle(comfort.head.forward, target - corrected) < 3f,
            "F9 keeps a valid horizontal position and faces the active target");
        Vector3 invalid = comfort.tentFootprint.bounds.center;
        invalid.x = comfort.tentFootprint.bounds.max.x - .10f;
        invalid.z = comfort.tentFootprint.bounds.min.z + .10f;
        root.position += new Vector3(invalid.x - corrected.x, 0f, invalid.z - corrected.z);
        yield return Frames(.15f);
        Keys(Key.F9);
        yield return Frames(.18f);
        Keys();
        Vector3 nearest = comfort.safePoints[1];
        Require(Vector2.Distance(new Vector2(nearest.x, nearest.z),
            new Vector2(comfort.head.position.x, comfort.head.position.z)) < .025f,
            "F9 sends an invalid position to the nearest eligible corner");
        root.position = start;
    }

    static Vector3 ReadDevicePosition(string field)
    {
        var state = typeof(XRDeviceSimulator).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)
            .GetValue(simulator);
        return (Vector3)state.GetType().GetField("devicePosition").GetValue(state);
    }

    static IEnumerator VerifyShortPoleRayGrab(XRGrabInteractable pole)
    {
        var target = pole.colliders[0].bounds.center;
        Vector3 rayStart = target + new Vector3(0f, .45f, -.12f);
        Quaternion rotation = Quaternion.LookRotation(target - rayStart);
        SetPose(rayStart, rotation);
        yield return Frames(.35f);
        SetPose(controller.transform.position + rayStart - ray.rayOriginTransform.position, rotation);
        yield return Frames(.35f);
        Keys(Key.G);
        yield return Frames(.20f);
        if (!pole.interactorsSelecting.Contains(ray))
        {
            var valid = new System.Collections.Generic.List<IXRInteractable>();
            ray.GetValidTargets(valid);
            ray.TryGetCurrent3DRaycastHit(out var hit);
            Debug.Log($"I02 ray diagnostics: {ray.name}, origin {ray.rayOriginTransform.position}, aim {ray.rayOriginTransform.forward}, target {target}, hit {hit.collider}, valid {valid.Count}, selectors {string.Join(",", pole.interactorsSelecting.Select(x => x.transform.name))}");
        }
        yield return Until(() => pole.interactorsSelecting.Contains(ray), "Ray grabs the short pole from the mat");
        SetPose(controller.transform.position + Vector3.down * .85f, controller.transform.rotation);
        yield return Frames(.25f);
        var ground = pole.GetComponent<AssemblyGroundGrab>();
        Require(ground.physicalBounds.bounds.min.y >= -.002f, "Held short pole stays above ground by its collider bounds");
        Keys();
        yield return Frames(.23f);
        Require(ground.physicalBounds.bounds.min.y >= -.002f, "Released short pole stays above ground");
        yield return Grab(pole);
    }

    static IEnumerator Stake()
    {
        yield return Grab(flow.stake);
        yield return MoveHeld(flow.stake.transform, flow.stakeSocket.transform.position + Vector3.up * .159f);
        Keys();
        yield return Until(() => flow.finishedStakes.activeSelf, "Stake release snaps and installs four hooks");
        Require(flow.finishedStakes.transform.childCount == 4 && IsGreen() &&
            flow.hint.text == "Tent base secured" && !flow.poleStep.activeSelf, "Step 1 green feedback before advance");
    }

    static IEnumerator Pole(XRGrabInteractable pole)
    {
        yield return Grab(pole);
        yield return MoveHeld(pole.transform.Find("Male Shoulder"), flow.poleSocket.transform.position);
        yield return Until(() => IsSocketReady(flow.poleSocket), "Step 2 preview is green before release");
        Keys();
        yield return Until(() => flow.poleSocket.hasSelection && flow.finishedPoles.activeSelf,
            "Pole release snaps and reveals both support poles");
        Require(IsGreen() && flow.hint.text == "Tent poles assembled" && !flow.raiseStep.activeSelf &&
            flow.finishedPoles.transform.childCount == 2, "Step 2 green feedback before advance");
    }

    static IEnumerator Grab(XRGrabInteractable item)
    {
        var target = item.colliders[0].bounds.center;
        SetPose(controller.transform.position + target - hand.transform.position, Quaternion.identity);
        yield return Frames(.18f);
        Keys(Key.G);
        yield return Until(() => item.interactorsSelecting.Contains(hand), "Simulated grip grabs " + item.name);
    }

    static IEnumerator MoveHeld(Transform reference, Vector3 target)
    {
        for (int i = 0; i < 4; i++)
        {
            Vector3 delta = target - reference.position;
            if (delta.magnitude < .015f) break;
            SetPose(controller.transform.position + delta, controller.transform.rotation);
            yield return Frames(.16f);
        }
        Require(Vector3.Distance(reference.position, target) < .05f, "Held model reaches socket target");
    }

    static IEnumerator Reset(Vector3 stakeStart, XRGrabInteractable pole, Vector3 poleStart, string stage)
    {
        Keys(Key.Backspace);
        yield return Frames(.15f);
        Keys();
        yield return Frames(.13f);
        Require(flow.progress.text == "STEP 1 / 4" && flow.stakeStep.activeSelf && !flow.finishedStakes.activeSelf &&
            !flow.finishedPoles.activeSelf && !flow.poleStep.activeSelf &&
            Vector3.Distance(stakeStart, flow.stake.transform.localPosition) < .002f &&
            Vector3.Distance(poleStart, pole.transform.localPosition) < .002f &&
            Vector3.Distance(bentStart, flow.bentPole.transform.localPosition) < .002f &&
            flow.flatFabric.activeSelf && !flow.raisedTent.activeSelf && flow.straightPole.activeSelf &&
            !flow.installedRainfly.activeSelf &&
            Vector3.Distance(buckleStart, flow.rainflyBuckle.transform.localPosition) < .002f,
            "Reset from " + stage);
    }

    static IEnumerator ClickReset()
    {
        var target = flow.reset.transform.position;
        var position = target - Vector3.forward * .50f;
        SetPose(position, Quaternion.identity);
        yield return Frames(.25f);
        var origin = ray.rayOriginTransform;
        SetPose(controller.transform.position + position - origin.position, Quaternion.identity);
        yield return Frames(.2f);
        InputSystem.QueueStateEvent(mouse, new MouseState().WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Left));
        yield return Frames(.18f);
        InputSystem.QueueStateEvent(mouse, new MouseState());
        yield return Until(() => flow.stakeStep.activeSelf, "Simulator Trigger clicks RESET");
    }

    static void SetPose(Vector3 worldPosition, Quaternion worldRotation)
    {
        // Set the simulated hardware pose. The simulator still supplies tracking and all grip/trigger state.
        var trackingSpace = controller.transform.parent;
        object state = RightState.GetValue(simulator);
        var type = state.GetType();
        type.GetField("devicePosition").SetValue(state, trackingSpace.InverseTransformPoint(worldPosition));
        type.GetField("deviceRotation").SetValue(state, Quaternion.Inverse(trackingSpace.rotation) * worldRotation);
        RightState.SetValue(simulator, state);
        typeof(XRDeviceSimulator).GetField("m_RightControllerEuler", BindingFlags.Instance | BindingFlags.NonPublic)
            .SetValue(simulator, (Quaternion.Inverse(trackingSpace.rotation) * worldRotation).eulerAngles);
    }

    static bool IsSocketReady(XRSocketInteractor socket)
    {
        var zone = socket.GetComponent<AssemblySocketTarget>();
        var block = new MaterialPropertyBlock();
        zone.guides[0].GetPropertyBlock(block);
        Color preview = block.GetColor(Shader.PropertyToID("_BaseColor"));
        return zone.IsReady && preview.g > preview.r + .25f && !socket.hasSelection;
    }

    static bool IsGreen() => flow.hint.color.g > flow.hint.color.r + .25f;

    static void Keys(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));

    static IEnumerator Frames(float seconds)
    {
        var until = Time.realtimeSinceStartup + seconds;
        while (Time.realtimeSinceStartup < until) yield return null;
    }

    static IEnumerator Until(Func<bool> condition, string message)
    {
        var until = Time.realtimeSinceStartup + 3f;
        while (!condition() && Time.realtimeSinceStartup < until) yield return null;
        Require(condition(), message);
    }

    static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException("I02 simulator: " + message);
        Debug.Log("I02 SIMULATOR PASS: " + message);
    }
}







