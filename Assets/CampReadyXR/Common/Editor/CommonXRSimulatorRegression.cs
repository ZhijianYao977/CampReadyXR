using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.Utilities;
using Unity.XR.CoreUtils;
using CampReadyXR;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
using UnityEngine.XR.Interaction.Toolkit.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

[InitializeOnLoad]
public static class CommonXRSimulatorRegression
{
    const string Pending = "CampReady.CommonXRSimulatorRegression";
    const string GroundOnly = "CampReady.CommonXRSimulatorRegression.GroundOnly";
    static System.Collections.Generic.Stack<IEnumerator> run;
    static Keyboard keyboard;
    static Mouse mouse;
    static InputSettings previousSettings;
    static XRDeviceSimulator simulator;
    static CommonXRSimulatorRegression()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("CampReady XR/Test T00 Common XR in XR Device Simulator")]
    public static void Start()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Run the simulator regression from Edit Mode.");
        EditorSceneManager.OpenScene(CommonXRBaselineSetup.ScenePath);
        SessionState.SetBool(Pending, true);
        EditorApplication.EnterPlaymode();
    }

    [MenuItem("CampReady XR/Test T00 Common Ground in XR Device Simulator")]
    public static void StartGround()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Run the simulator regression from Edit Mode.");
        SessionState.SetBool(GroundOnly, true);
        Start();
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
        bool groundOnly = SessionState.GetBool(GroundOnly, false);
        SessionState.EraseBool(GroundOnly);
        run.Push(groundOnly ? VerifyGround() : Verify());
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

    static IEnumerator VerifyGround()
    {
        var rig = One<XROrigin>();
        simulator = One<XRDeviceSimulator>();
        var floor = GameObject.Find("Common Ground");
        var surface = floor.GetComponentInChildren<BoxCollider>();
        Require(surface.enabled &&
            !surface.isTrigger && Mathf.Abs(surface.bounds.max.y) < .001f,
            "T00 uses the reusable solid ground prefab with its surface at Y=0");

        yield return WaitFor(.22f);
        var controller = rig.GetComponent<CharacterController>();
        rig.transform.position += Vector3.up * .32f;
        Physics.SyncTransforms();
        var hit = controller.Move(Vector3.down * .75f);
        float groundHeight = rig.transform.position.y;
        Require((hit & CollisionFlags.Below) != 0 && controller.isGrounded &&
            groundHeight > -.08f && groundHeight < .12f,
            "CharacterController sweeps down and collides with the ground");

        var start = rig.transform.position;
        yield return SelectHand(Key.T);
        yield return Stick(Vector2.up, .45f);
        float heightDelta = Mathf.Abs(rig.transform.position.y - groundHeight);
        Require(rig.transform.position.z - start.z > .10f && heightDelta < .06f &&
            rig.Camera.transform.position.y > surface.bounds.max.y + .5f,
            "Player moves with the XRI left stick and stays on the ground");

        var right = FindController(rig, "Right Controller");
        yield return SelectHand(Key.Y);
        var direct = right.GetComponentInChildren<XRDirectInteractor>();
        var cube = One<XRGrabInteractable>();
        var guard = cube.GetComponent<GroundedGrabTransformer>();
        var body = cube.GetComponent<Rigidbody>();
        Require(guard != null && guard.floor == surface && !body.isKinematic && body.useGravity,
            "The T00 cube uses common grounding and stays dynamic when released");

        PlaceCube(cube);
        yield return WaitFor(.18f);
        var initial = cube.transform.position;
        SetPose(right, initial, Quaternion.identity, "Right");
        yield return WaitFor(.15f);
        SetPose(right, right.transform.position + initial - direct.transform.position, Quaternion.identity, "Right");
        yield return WaitFor(.16f);
        Keys(Key.G);
        yield return Until(() => cube.interactorsSelecting.Contains(direct), "Simulated direct Grip grabs the grounded test cube");

        var tilted = Quaternion.Euler(0, 0, 45f);
        SetPose(right, new Vector3(initial.x, -.26f, initial.z), tilted, "Right");
        yield return WaitFor(.30f);
        Vector3 bottom = guard.physicalBounds.bounds.min;
        Require(right.transform.position.y < surface.bounds.max.y - .15f && cube.isSelected &&
            Quaternion.Angle(cube.transform.rotation, Quaternion.identity) > 25f &&
            bottom.y >= surface.bounds.max.y - .003f && cube.transform.position.y > .15f,
            "Tilted held box stays above the floor while the tracked hand passes below it");

        Keys();
        yield return Until(() => !cube.isSelected && !body.isKinematic, "Grip release restores a dynamic object");
        yield return WaitFor(.25f);
        Require(guard.physicalBounds.bounds.min.y >= surface.bounds.max.y - .003f,
            "Released box remains above the floor under gravity");

        // Deliberately introduce a bad free pose to exercise the correction after the grab ends.
        body.position = new Vector3(initial.x, surface.bounds.max.y - .035f, initial.z);
        body.velocity = Vector3.down;
        Physics.SyncTransforms();
        yield return WaitFor(.22f);
        Require(!cube.isSelected && guard.physicalBounds.bounds.min.y >= surface.bounds.max.y - .003f,
            "The common correction recovers an unheld box from a penetrating pose");
        Debug.Log("COMMON GROUND SIMULATOR PASSED");
    }

    static IEnumerator Verify()
    {
        var rig = One<XROrigin>();
        Require(rig.transform.lossyScale == Vector3.one &&
            rig.RequestedTrackingOriginMode == XROrigin.TrackingOriginMode.Floor, "Unit scale and Floor tracking requested");
        Require(One<Camera>() == rig.Camera && Camera.main == rig.Camera &&
            One<AudioListener>().gameObject == rig.Camera.gameObject, "One active XR Origin, Main Camera and Audio Listener");

        var manager = One<XRInteractionManager>();
        var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(CommonXRBaselineSetup.ActionsPath);
        Require(One<InputActionManager>().actionAssets.Contains(actions) &&
            One<EventSystem>().currentInputModule is XRUIInputModule &&
            One<TrackedDeviceGraphicRaycaster>().GetComponent<Canvas>().renderMode == RenderMode.WorldSpace,
            "Shared action asset, interaction manager and tracked World Space UI");
        simulator = One<XRDeviceSimulator>();
        Require(simulator.transform.root.CompareTag("EditorOnly"), "Simulator root is excluded from player builds");
        var dependencies = AssetDatabase.GetDependencies(CommonXRBaselineSetup.RigPath, true);
        Require(dependencies.Contains(CommonXRBaselineSetup.ActionsPath) &&
            !dependencies.Any(path => path.StartsWith("Assets/CampReadyXR/Modules/I02_Assembly/", StringComparison.Ordinal) ||
                path.Contains("/XR Device Simulator/")), "Rig dependencies are independent from Assembly and the simulator");
        Require(rig.GetComponentsInChildren<Component>(true).All(component => component != null),
            "Public prefab has no missing components");

        var cube = One<XRGrabInteractable>();
        var button = UnityEngine.Object.FindObjectsOfType<Button>().Single(item => item.name == "Test Button");
        var feedback = button.transform.parent.Find("Feedback").gameObject;
        var left = FindController(rig, "Left Controller");
        var right = FindController(rig, "Right Controller");


        VerifyStickBindings(actions);
        yield return SelectHand(Key.T);
        Vector3 before = rig.transform.position;
        yield return Stick(Vector2.up, .45f);
        Debug.Log($"T00 move positions before={before} after={rig.transform.position} eye={rig.Camera.transform.position}");
        Require(rig.transform.position.z > before.z + .10f &&
            Vector3.Distance(rig.Camera.transform.position, rig.transform.position) > .5f,
            "Left stick moves the rig and tracked world poses update");

        yield return SelectHand(Key.Y);
        var originalRotation = rig.transform.rotation;
        var turnPosition = rig.transform.position;
        yield return Stick(Vector2.right, .22f);
        yield return WaitFor(.19f);
        Require(Mathf.Abs(Quaternion.Angle(originalRotation, rig.transform.rotation) - 45f) < 3f &&
            Vector3.Distance(turnPosition, rig.transform.position) < .12f, "Right stick produces one 45 degree Snap Turn");
        var provider = One<TeleportationProvider>();
        var area = One<TeleportationArea>();
        Require(area.interactionLayers.value == CommonXRBaselineSetup.TeleportMask && provider.isActiveAndEnabled,
            "Teleport surface and provider have matching setup");
        var target = area.GetComponent<Collider>().bounds.center;
        target.y = area.GetComponent<Collider>().bounds.max.y;
        yield return Aim(right, right.GetComponentsInChildren<XRRayInteractor>(true).Single(r => r.name == "Teleport Interactor"),
            target + new Vector3(0f, .52f, -.67f), target, "Right");
        var teleportRay = right.GetComponentsInChildren<XRRayInteractor>(true).Single(r => r.name == "Teleport Interactor");
        yield return Stick(Vector2.up, .65f, () => teleportRay.interactablesSelected.Contains(area));
        Keys();
        yield return Until(() =>
        {
            Vector3 head = rig.Camera.transform.position;
            return Mathf.Abs(head.x - target.x) < .43f && Mathf.Abs(head.z - target.z) < .43f;
        }, "Releasing the right stick teleports onto the marked surface");
        if (!simulator.manipulatingRightDevice) yield return SelectHand(Key.Y);
        yield return TestHand(left, Key.T, "Left", cube, button, feedback, manager);
        yield return TestHand(right, Key.Y, "Right", cube, button, feedback, manager);
        Debug.Log("COMMON XR V1.0 SIMULATOR PASSED");
    }

    static T One<T>() where T : Behaviour
    {
        var found = UnityEngine.Object.FindObjectsOfType<T>().Where(item => item.isActiveAndEnabled).ToArray();
        Require(found.Length == 1, $"Exactly one active {typeof(T).Name} ({found.Length})");
        return found[0];
    }

    static ActionBasedController FindController(XROrigin rig, string name) =>
        rig.GetComponentsInChildren<ActionBasedController>(true).Single(component => component.name == name);

    static IEnumerator TestHand(ActionBasedController controller, Key toggle, string side,
        XRGrabInteractable cube, Button button, GameObject feedback, XRInteractionManager manager)
    {
        yield return SelectHand(toggle);
        var direct = controller.GetComponentInChildren<XRDirectInteractor>(true);
        var ray = controller.GetComponentsInChildren<XRRayInteractor>(true).Single(r => r.name == "Ray Interactor");
        yield return Until(() => controller.isActiveAndEnabled && direct.isActiveAndEnabled && ray.isActiveAndEnabled &&
            controller.selectAction.action.enabled && controller.uiPressAction.action.enabled,
            side + " tracking, Direct/Ray, Grip and Trigger actions active");
        Require(direct.interactionManager == manager && ray.interactionManager == manager, side + " uses the common manager");

        PlaceCube(cube);
        yield return WaitFor(.12f);
        var initial = cube.transform.position;
        SetPose(controller, initial, Quaternion.identity, side);
        yield return WaitFor(.15f);
        SetPose(controller, controller.transform.position + initial - direct.transform.position, Quaternion.identity, side);
        yield return WaitFor(.16f);
        Keys(Key.G);
        yield return Until(() => cube.interactorsSelecting.Contains(direct), side + " direct Grip grabs the cube");
        SetPose(controller, controller.transform.position + Vector3.up * .32f, Quaternion.identity, side);
        yield return Until(() => cube.transform.position.y > initial.y + .17f, side + " direct grab follows the tracked hand");
        Keys();
        yield return Until(() => !cube.isSelected, side + " direct Grip release");
        yield return WaitFor(.25f);

        PlaceCube(cube);
        yield return WaitFor(.15f);
        var center = cube.colliders[0].bounds.center;
        yield return Aim(controller, ray, center + new Vector3(0, .28f, -.60f), center, side);
        Keys(Key.G);
        yield return Until(() => cube.interactorsSelecting.Contains(ray), side + " ray Grip grabs the cube");
        Keys();
        yield return Until(() => !cube.isSelected, side + " ray Grip release");

        feedback.SetActive(false);
        var point = button.transform.position;
        yield return Aim(controller, ray, point - Vector3.forward * .50f, point, side);
        InputSystem.QueueStateEvent(mouse, new MouseState().WithButton(MouseButton.Left));
        yield return WaitFor(.18f);
        InputSystem.QueueStateEvent(mouse, new MouseState());
        yield return Until(() => feedback.activeSelf, side + " ray Trigger clicks World Space UI");
    }

    static void PlaceCube(XRGrabInteractable cube)
    {
        var body = cube.GetComponent<Rigidbody>();
        body.velocity = body.angularVelocity = Vector3.zero;
        body.position = new Vector3(-.4f, .126f, 1.25f);
        body.rotation = Quaternion.identity;
    }

    static IEnumerator Aim(ActionBasedController controller, XRRayInteractor ray, Vector3 start, Vector3 target, string side)
    {
        Quaternion rotation = Quaternion.LookRotation(target - start);
        SetPose(controller, start, rotation, side);
        yield return WaitFor(.27f);
        SetPose(controller, controller.transform.position + start - ray.rayOriginTransform.position, rotation, side);
        yield return WaitFor(.32f);
    }

    static void SetPose(ActionBasedController controller, Vector3 position, Quaternion rotation, string side)
    {
        var space = controller.transform.parent;
        var pose = Field("m_" + side + "ControllerState");
        var state = (XRSimulatedControllerState)pose.GetValue(simulator);
        state.devicePosition = space.InverseTransformPoint(position);
        state.deviceRotation = Quaternion.Inverse(space.rotation) * rotation;
        pose.SetValue(simulator, state);
        Field("m_" + side + "ControllerEuler").SetValue(simulator, state.deviceRotation.eulerAngles);
    }

    static FieldInfo Field(string name) =>
        typeof(XRDeviceSimulator).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);

    static void VerifyStickBindings(InputActionAsset actions)
    {
        foreach (var side in new[] { "Left", "Right" })
        {
            var map = actions.FindActionMap("XRI " + side + "Hand Locomotion", true);
            foreach (var name in new[] { "Move", "Snap Turn", "Teleport Mode Activate", "Teleport Select", "Teleport Direction" })
            {
                var action = map.FindAction(name, true);
                Require(action.bindings.Count == 1 && action.bindings[0].path.Contains("{" + side + "Hand}/{Primary2DAxis}"),
                    side + " " + name + " is bound to the stock XR controller axis");
            }
        }
    }

    static IEnumerator Stick(Vector2 value, float seconds, Func<bool> expectedHeldState = null)
    {
        Keys(value == Vector2.right ? Key.D : Key.W);
        bool observed = false;
        float until = Time.realtimeSinceStartup + seconds;
        while (Time.realtimeSinceStartup < until)
        {
            yield return null;
            observed |= expectedHeldState?.Invoke() ?? false;
        }
        Keys();
        if (expectedHeldState != null) Require(observed, "Right stick forward selects the teleport surface");
        yield return WaitFor(.14f);
    }
    static IEnumerator SelectHand(Key key) => PressFor(key, .12f);
    static IEnumerator PressFor(Key key, float duration)
    {
        Keys(key);
        yield return WaitFor(duration);
        Keys();
        yield return WaitFor(.14f);
    }

    static void Keys(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));

    static IEnumerator WaitFor(float seconds)
    {
        float until = Time.realtimeSinceStartup + seconds;
        while (Time.realtimeSinceStartup < until) yield return null;
    }

    static IEnumerator Until(Func<bool> condition, string message)
    {
        float until = Time.realtimeSinceStartup + 3f;
        while (!condition() && Time.realtimeSinceStartup < until) yield return null;
        Require(condition(), message);
    }

    static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException("Common XR: " + message);
        Debug.Log("COMMON XR PASS: " + message);
    }
}















