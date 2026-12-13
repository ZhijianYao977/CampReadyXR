using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;

namespace CampReadyXR.Assembly
{
    [RequireComponent(typeof(XRSocketInteractor))]
    public sealed class AssemblySocketTarget : MonoBehaviour, IXRSelectFilter
    {
        public XRGrabInteractable part;
        public Transform connector, target;
        public Transform partAxis;
        public bool alignVertical;
        public float radius;
        public float maxAngle;
        public Renderer[] guides;

        XRSocketInteractor socket;
        MaterialPropertyBlock colorBlock;
        bool blocked, ready;
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int Emission = Shader.PropertyToID("_EmissionColor");

        public bool canProcess => isActiveAndEnabled;
        public bool IsReady => ready;

        void Awake()
        {
            socket = GetComponent<XRSocketInteractor>();
            socket.selectFilters.Add(this);
            part.selectEntered.AddListener(OnGrabbed);
            colorBlock = new MaterialPropertyBlock();
        }

        void OnDestroy()
        {
            if (part != null) part.selectEntered.RemoveListener(OnGrabbed);
        }

        void OnDisable()
        {
            blocked = false;
            SetReady(false);
        }

        void LateUpdate() => SetReady(!socket.hasSelection && IsValidPose());

        public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable) =>
            ReferenceEquals(interactable, part) && IsValidPose();

        bool IsValidPose()
        {
            if (blocked || !part.isActiveAndEnabled ||
                (connector.position - target.position).sqrMagnitude > radius * radius)
                return false;
            if (partAxis == null) return true;
            Vector3 from = alignVertical ? partAxis.up : partAxis.right;
            Vector3 to = alignVertical ? target.up : target.right;
            return Vector3.Angle(from, to) <= maxAngle;
        }

        public void BlockUntilGrabbed()
        {
            if (socket.hasSelection) return;
            blocked = true;
            SetReady(false);
        }

        void OnGrabbed(SelectEnterEventArgs args)
        {
            if (!(args.interactorObject is XRSocketInteractor)) blocked = false;
        }

        void SetReady(bool value)
        {
            if (ready == value) return;
            ready = value;
            foreach (var guide in guides)
            {
                if (!ready)
                {
                    guide.SetPropertyBlock(null);
                    continue;
                }
                guide.GetPropertyBlock(colorBlock);
                colorBlock.SetColor(BaseColor, new Color(.30f, .98f, .40f));
                colorBlock.SetColor(Emission, new Color(.09f, .62f, .14f));
                guide.SetPropertyBlock(colorBlock);
            }
        }
    }
}

