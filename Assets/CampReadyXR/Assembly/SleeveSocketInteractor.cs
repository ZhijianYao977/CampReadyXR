using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace CampReadyXR.Assembly
{
    public sealed class SleeveSocketInteractor : XRSocketInteractor
    {
        [SerializeField] XRGrabInteractable allowedRod;
        [SerializeField] Transform maleShoulder;
        [SerializeField] Transform mouth;
        [SerializeField] float maxShoulderDistance = 0.20f;
        [SerializeField] float maxAxisAngle = 35f;

        public override bool CanSelect(IXRSelectInteractable interactable)
        {
            if (!base.CanSelect(interactable) || !ReferenceEquals(interactable, allowedRod) ||
                maleShoulder == null || mouth == null)
                return false;

            return Vector3.Distance(maleShoulder.position, mouth.position) <= maxShoulderDistance &&
                Vector3.Angle(allowedRod.transform.right, mouth.right) <= maxAxisAngle;
        }
    }
}
