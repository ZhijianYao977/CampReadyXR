using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace CampReadyXR.Assembly
{
    [DefaultExecutionOrder(100)]
    public sealed class AssemblyGroundGrab : GroundedGrabTransformer
    {
        public XRSocketInteractor groundInsertionSocket;
        Vector3 homePosition;
        Quaternion homeRotation;

        protected override bool AllowBelowFloor => groundInsertionSocket != null &&
            Grab.interactorsSelecting.Contains(groundInsertionSocket);

        new void Awake()
        {
            base.Awake();
            homePosition = transform.localPosition;
            homeRotation = transform.localRotation;
        }

        public void ReturnHome()
        {
            if (Grab.isSelected) Grab.interactionManager.CancelInteractableSelection((IXRSelectInteractable)Grab);
            transform.SetLocalPositionAndRotation(homePosition, homeRotation);
            Body.position = transform.position;
            Body.rotation = transform.rotation;
        }
    }
}
