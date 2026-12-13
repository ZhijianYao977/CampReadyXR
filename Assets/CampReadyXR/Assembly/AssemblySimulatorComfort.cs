using UnityEngine;
#if UNITY_EDITOR
using System.Reflection;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
#endif

namespace CampReadyXR.Assembly
{
    [DefaultExecutionOrder(-200)]
    public sealed class AssemblySimulatorComfort : MonoBehaviour
    {
#if UNITY_EDITOR
        public XRDeviceSimulator simulator;
        public Transform rigRoot;
        public Transform head;
        public AssemblyManager flow;
        public Collider floor;
        public Renderer tentFootprint, equipmentMat;
        public Vector3[] safePoints;
        public int[] safeStepMasks;
        const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
        // XRI 2.5.4 publishes these states itself. Adjust them before its normal Update.
        static readonly FieldInfo Hmd = typeof(XRDeviceSimulator).GetField("m_HMDState", PrivateInstance);
        static readonly FieldInfo Left = typeof(XRDeviceSimulator).GetField("m_LeftControllerState", PrivateInstance);
        static readonly FieldInfo Right = typeof(XRDeviceSimulator).GetField("m_RightControllerState", PrivateInstance);
        static readonly FieldInfo HeadEuler = typeof(XRDeviceSimulator).GetField("m_CenterEyeEuler", PrivateInstance);
        static readonly FieldInfo LeftEuler = typeof(XRDeviceSimulator).GetField("m_LeftControllerEuler", PrivateInstance);
        static readonly FieldInfo RightEuler = typeof(XRDeviceSimulator).GetField("m_RightControllerEuler", PrivateInstance);

        void Start()
        {
            if (simulator.isActiveAndEnabled) ResetRelativePose();
        }

        void Update()
        {
            var keys = Keyboard.current;
            if (keys == null || !simulator.isActiveAndEnabled) return;
            if (keys.f9Key.wasPressedThisFrame && flow != null)
            {
                SmartReset();
                return;
            }
            if (keys.f8Key.wasPressedThisFrame) ResetRelativePose();
            Vector3 direction = new Vector3(
                Axis(keys.leftArrowKey.isPressed, keys.rightArrowKey.isPressed),
                Axis(keys.pageDownKey.isPressed, keys.pageUpKey.isPressed),
                Axis(keys.downArrowKey.isPressed, keys.upArrowKey.isPressed));
            if (direction == Vector3.zero) return;
            Quaternion yaw = Quaternion.Euler(0f, head.eulerAngles.y, 0f);
            Vector3 offset = yaw * Vector3.ClampMagnitude(direction, 1f) * (1.3f * Time.unscaledDeltaTime);
            // Move the tracking origin as a unit without editing any device pose or input binding.
            offset.y = Mathf.Max(offset.y, .35f - head.position.y);
            rigRoot.position += offset;
        }

        void SmartReset()
        {
            var socket = flow.CurrentSocket;
            var target = socket != null ? socket.GetComponent<AssemblySocketTarget>() : null;
            bool installed = socket != null && socket.hasSelection;
            bool operating = socket != null && socket.isActiveAndEnabled && !installed;
            if (operating && target != null) target.BlockUntilGrabbed();

            // Return only loose pieces. A socket selection represents an installed part.
            if (target != null) ReleaseHand(target.part, installed);
            if (flow.CurrentStep == 1 && flow.receiverPole != null)
                ReleaseHand(flow.receiverPole.GetComponent<XRGrabInteractable>(), installed);

            Vector3 current = head.position;
            Vector3 destination = current;
            int currentStep = flow.CurrentStep;
            if (!IsSafe(current))
            {
                float bestDistance = float.PositiveInfinity;
                for (int i = 0; i < safePoints.Length; i++)
                {
                    if ((safeStepMasks[i] & (1 << currentStep)) == 0 || !IsSafe(safePoints[i])) continue;
                    Vector3 delta = safePoints[i] - current;
                    float distance = delta.x * delta.x + delta.z * delta.z;
                    if (distance >= bestDistance) continue;
                    destination = safePoints[i];
                    bestDistance = distance;
                }
            }

            destination.y = floor.bounds.max.y + 1.63f;
            Vector3 operation = operating && target != null ? target.target.position : tentFootprint.bounds.center;
            Vector3 look = operation - destination;
            var tracking = head.parent;
            Quaternion worldLook = Quaternion.LookRotation(look, Vector3.up);
            rigRoot.position += destination - current;
            ResetRelativePose((Quaternion.Inverse(tracking.rotation) * worldLook).eulerAngles);
        }

        bool IsSafe(Vector3 point)
        {
            Bounds bounds = floor.bounds;
            return point.x >= bounds.min.x + .26f && point.x <= bounds.max.x - .26f &&
                point.z >= bounds.min.z + .26f && point.z <= bounds.max.z - .26f &&
                !InsideFootprint(point, tentFootprint.bounds, .16f) &&
                (flow.CurrentStep != 1 || !InsideFootprint(point, equipmentMat.bounds, .08f));
        }

        static bool InsideFootprint(Vector3 point, Bounds footprint, float margin) =>
            point.x >= footprint.min.x - margin && point.x <= footprint.max.x + margin &&
            point.z >= footprint.min.z - margin && point.z <= footprint.max.z + margin;

        static void ReleaseHand(XRGrabInteractable part, bool preservePose)
        {
            if (part == null || !part.isSelected) return;
            foreach (var selection in part.interactorsSelecting)
            {
                if (selection is XRSocketInteractor) continue;
                if (!preservePose && part.TryGetComponent<AssemblyGroundGrab>(out var grounded))
                    grounded.ReturnHome();
                else
                    part.interactionManager.CancelInteractableSelection((IXRSelectInteractable)part);
                return;
            }
        }

        static float Axis(bool negative, bool positive) => (positive ? 1f : 0f) - (negative ? 1f : 0f);

        void ResetRelativePose(Vector3? forcedAngles = null)
        {
            var hmd = (XRSimulatedHMDState)Hmd.GetValue(simulator);
            var euler = forcedAngles ?? new Vector3(0f, hmd.centerEyeRotation.eulerAngles.y, 0f);
            var orientation = Quaternion.Euler(euler);
            hmd.centerEyeRotation = hmd.deviceRotation = orientation;
            Hmd.SetValue(simulator, hmd);
            HeadEuler.SetValue(simulator, euler);
            SetHand(Left, LeftEuler, new Vector3(-.25f, -.31f, .38f));
            SetHand(Right, RightEuler, new Vector3(.25f, -.31f, .38f));

            void SetHand(FieldInfo field, FieldInfo eulerField, Vector3 offset)
            {
                var state = (XRSimulatedControllerState)field.GetValue(simulator);
                var handEuler = new Vector3(0f, euler.y, 0f);
                var handRotation = Quaternion.Euler(handEuler);
                state.devicePosition = hmd.centerEyePosition + handRotation * offset;
                state.deviceRotation = handRotation;
                field.SetValue(simulator, state);
                eulerField.SetValue(simulator, handEuler);
            }
        }
#endif
    }
}

