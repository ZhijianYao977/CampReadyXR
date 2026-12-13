using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Transformers;

namespace CampReadyXR
{
    // Constrains the held object's physical box, not the tracked hand or its grab target.
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(XRGrabInteractable))]
    public class GroundedGrabTransformer : XRGeneralGrabTransformer
    {
        public BoxCollider physicalBounds;
        public Collider floor;
        public Collider[] grabTargets = Array.Empty<Collider>();

        protected XRGrabInteractable Grab { get; private set; }
        protected Rigidbody Body { get; private set; }
        protected virtual bool AllowBelowFloor => false;

        protected new void Awake()
        {
            base.Awake();
            Grab = GetComponent<XRGrabInteractable>();
            Body = GetComponent<Rigidbody>();
            if (physicalBounds != null && !Grab.colliders.Contains(physicalBounds))
                Grab.colliders.Add(physicalBounds);
        }

        protected void OnEnable() => SetProxyCollisionIgnored(true);
        protected void OnDisable() => SetProxyCollisionIgnored(false);

        void SetProxyCollisionIgnored(bool ignored)
        {
            if (floor == null) return;
            foreach (var target in grabTargets)
                if (target != null && target != physicalBounds) Physics.IgnoreCollision(target, floor, ignored);
        }

        public override void Process(XRGrabInteractable grabInteractable,
            XRInteractionUpdateOrder.UpdatePhase updatePhase, ref Pose targetPose, ref Vector3 localScale)
        {
            base.Process(grabInteractable, updatePhase, ref targetPose, ref localScale);
            targetPose.position.y += LiftRequired(targetPose.position, targetPose.rotation);
        }

        public float LiftRequired(Vector3 position, Quaternion rotation)
        {
            if (floor == null || physicalBounds == null || AllowBelowFloor) return 0f;
            Vector3 scale = transform.lossyScale;
            Vector3 half = Vector3.Scale(physicalBounds.size * .5f, scale);
            Vector3 center = position + rotation * Vector3.Scale(physicalBounds.center, scale);
            float verticalRadius = Mathf.Abs((rotation * Vector3.right).y * half.x) +
                Mathf.Abs((rotation * Vector3.up).y * half.y) +
                Mathf.Abs((rotation * Vector3.forward).y * half.z);
            return Mathf.Max(0f, floor.bounds.max.y + verticalRadius - center.y);
        }

        protected void LateUpdate()
        {
            float lift = LiftRequired(transform.position, transform.rotation);
            if (lift <= 0f) return;
            Vector3 corrected = transform.position + Vector3.up * lift;
            Body.position = corrected;
            transform.position = corrected;
            if (!Body.isKinematic && Body.velocity.y < 0f)
                Body.velocity = Vector3.ProjectOnPlane(Body.velocity, Vector3.up);
        }
    }
}
