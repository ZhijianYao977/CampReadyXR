using UnityEngine;

namespace CampReadyXR.Assembly
{
    [RequireComponent(typeof(LineRenderer))]
    public sealed class AnchoredAssemblyPole : MonoBehaviour
    {
        public Transform fixedEnd, movingEnd;
        public LineRenderer rod { get; private set; }
        public float archHeight = 1.08f;
        const int Samples = 41;

        void Awake() => rod = GetComponent<LineRenderer>();

        void OnEnable()
        {
            rod.positionCount = Samples;
            UpdateCurve();
        }

        void LateUpdate() => UpdateCurve();

        void UpdateCurve()
        {
            Vector3 start = fixedEnd.position;
            Vector3 end = movingEnd.position;
            for (int i = 0; i < Samples; i++)
            {
                float t = (float)i / (Samples - 1);
                Vector3 point = Vector3.Lerp(start, end, t);
                point.y += Mathf.Sin(t * Mathf.PI) * archHeight;
                rod.SetPosition(i, point);
            }
        }
    }
}

