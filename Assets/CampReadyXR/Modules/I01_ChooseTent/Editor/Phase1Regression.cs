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
public static class Phase1Regression
{
    const string Pending = "CampReady.Phase1Regression";
    const string GroundOnly = "CampReady.Phase1Regression.GroundOnly";
    static System.Collections.Generic.Stack<IEnumerator> run;
    static Keyboard keyboard;
    static Mouse mouse;
    static InputSettings previousSettings;
    static XRDeviceSimulator simulator;
    static Phase1Regression()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("CampReady XR/Test Phase1 UI")]
    public static void Start()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Run the simulator regression from Edit Mode.");
        EditorSceneManager.OpenScene("Assets/CampReadyXR/Modules/I01_ChooseTent/Scenes/I01_ProductUI.unity");
        SessionState.SetBool(Pending, true);
        EditorApplication.EnterPlaymode();
    }

    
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

    static IEnumerator Verify(){
 yield return WaitFor(1f);var rig=One<XROrigin>();simulator=One<XRDeviceSimulator>();var app=One<CampReadyApp>();
 Require(One<EventSystem>().currentInputModule is XRUIInputModule,"Common XR UI input module");Require(One<Camera>()==Camera.main,"Single camera");One<AudioListener>();int outputs=0;app.ProductSelected+=value=>outputs++;
 System.IO.Directory.CreateDirectory("C:/dev/Codex/Logs/I01Materials/Screenshots");
 ParkHands(rig);yield return WaitFor(.3f);Capture("C:/dev/Codex/Logs/I01Materials/Screenshots/Main.png");yield return WaitFor(.5f);
 yield return ClickUI("Camping Experience",rig,"Right",Key.Y);Require(app.CurrentPage==CampReadyApp.Page.Product,"Camping opens product page");
 yield return ClickUI("Olive",rig,"Right",Key.Y);Require(app.CurrentColor.id=="olive","Trigger selects Olive");
 foreach(var label in new[]{"Sand Khaki","Ivory Brick","Slate Blue","Olive"}){yield return ClickUI(label,rig,"Right",Key.Y);Require(app.CurrentColor.label==label,"Trigger color "+label);ParkHands(rig);yield return WaitFor(.25f);Capture("C:/dev/Codex/Logs/I01Materials/Screenshots/Color-"+app.CurrentColor.id+".png");}
 yield return ClickUI("Continue",rig,"Right",Key.Y);Require(outputs==1,"Exactly one selection event");Require(app.LastSelection.productId=="cloud-up-pro"&&app.LastSelection.colorId=="olive","Selection output");
 Require(!UnityEngine.Object.FindObjectsOfType<Button>().Single(x=>x.name=="Second tent").interactable,"Coming Soon disabled");
 ParkHands(rig);UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);yield return WaitFor(.2f);Capture("C:/dev/Codex/Logs/I01Materials/Screenshots/Product.png");yield return WaitFor(.5f);
 yield return ClickUI("Switch Route",rig,"Left",Key.T);Require(app.CurrentRoute==CampReadyApp.Route.Assembly,"Left Trigger switches route");
 yield return ClickUI("Main Menu",rig,"Left",Key.T);Require(app.CurrentPage==CampReadyApp.Page.Main,"Return to menu");
 yield return ClickUI("Product & Assembly",rig,"Left",Key.T);Require(app.CurrentPage==CampReadyApp.Page.Product&&app.CurrentRoute==CampReadyApp.Route.Assembly,"Assembly route enters product page");
 Debug.Log("PHASE1_UI_SIMULATOR_PASS");EditorApplication.Exit(0);
 }
 static IEnumerator ClickUI(string name,XROrigin rig,string side,Key key){var button=UnityEngine.Object.FindObjectsOfType<Button>().Single(x=>x.name==name);if(side=="Right"?!simulator.manipulatingRightDevice:!simulator.manipulatingLeftDevice)yield return SelectHand(key);var controller=FindController(rig,side+" Controller");var ray=controller.GetComponentsInChildren<XRRayInteractor>(true).First(x=>x.name!="Teleport Interactor");var point=button.transform.TransformPoint(((RectTransform)button.transform).rect.center);yield return Aim(controller,ray,point-Vector3.forward*.6f,point,side);Capture("C:/dev/Codex/Logs/I01Materials/Screenshots/Hover-"+name.Replace(" ","-").Replace("&","and")+".png");InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return WaitFor(.2f);InputSystem.QueueStateEvent(mouse,new MouseState());yield return WaitFor(.4f);}


    static void ParkHands(XROrigin rig){SetPose(FindController(rig,"Left Controller"),new Vector3(-.25f,.65f,.35f),Quaternion.identity,"Left");SetPose(FindController(rig,"Right Controller"),new Vector3(.25f,.65f,.35f),Quaternion.identity,"Right");}
    static Vector3? captureEye; static Quaternion captureRotation; static void Capture(string path){var camera=Camera.main;if(captureEye.HasValue && (Vector3.Distance(captureEye.Value,camera.transform.position)>.001f || Quaternion.Angle(captureRotation,camera.transform.rotation)>.1f))throw new Exception("Capture viewpoint changed");captureEye=camera.transform.position;captureRotation=camera.transform.rotation;Debug.Log("VISUAL_CAPTURE "+path+" eye="+camera.transform.position+" rotation="+camera.transform.rotation);var rt=new RenderTexture(1514,852,24);rt.Create();UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});var old=RenderTexture.active;RenderTexture.active=rt;var tex=new Texture2D(1514,852,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1514,852),0,0);tex.Apply();System.IO.File.WriteAllBytes(path,tex.EncodeToPNG());RenderTexture.active=old;UnityEngine.Object.DestroyImmediate(tex);rt.Release();UnityEngine.Object.DestroyImmediate(rt);}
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















