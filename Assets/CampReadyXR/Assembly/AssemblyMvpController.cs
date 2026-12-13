using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

namespace CampReadyXR.Assembly
{
    public sealed class AssemblyMvpController : MonoBehaviour
    {
        [SerializeField] XRGrabInteractable rodA;
        [SerializeField] SleeveSocketInteractor sleeveSocket;
        [SerializeField] Renderer sleeveRenderer;
        [SerializeField] Text statusText;
        [SerializeField] GameObject successMarker;

        Vector3 startPosition;
        Quaternion startRotation;
        Color initialColor;
        bool resetting;

        void Awake()
        {
            startPosition = rodA.transform.localPosition;
            startRotation = rodA.transform.localRotation;
            initialColor = sleeveRenderer.material.color;
            sleeveSocket.selectEntered.AddListener(OnSelected);
            sleeveSocket.selectExited.AddListener(OnDeselected);
            RefreshFeedback();
        }

        void OnDestroy()
        {
            if (sleeveSocket == null) return;
            sleeveSocket.selectEntered.RemoveListener(OnSelected);
            sleeveSocket.selectExited.RemoveListener(OnDeselected);
        }

        void Update()
        {
            if (Keyboard.current != null && Keyboard.current.backspaceKey.wasPressedThisFrame)
                ResetAssembly();
        }

        void OnSelected(SelectEnterEventArgs _) { RefreshFeedback(); }
        void OnDeselected(SelectExitEventArgs _) { RefreshFeedback(); }

        void RefreshFeedback()
        {
            if (resetting) return;
            bool complete = sleeveSocket.hasSelection &&
                ReferenceEquals(sleeveSocket.interactablesSelected[0], rodA);
            successMarker.SetActive(complete);
            statusText.text = complete ? "Assembly Complete" : "Insert pole A into pole B";
            statusText.color = complete ? Color.green : Color.white;
            sleeveRenderer.material.color = complete ? Color.green : initialColor;
        }

        public void ResetAssembly()
        {
            resetting = true;
            var selecting = new List<IXRSelectInteractor>(rodA.interactorsSelecting);
            foreach (var interactor in selecting)
                rodA.interactionManager.SelectExit(interactor, rodA);

            var body = rodA.GetComponent<Rigidbody>();
            if (!body.isKinematic)
            {
                body.velocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
            rodA.transform.localPosition = startPosition;
            rodA.transform.localRotation = startRotation;
            body.position = rodA.transform.position;
            body.rotation = rodA.transform.rotation;
            resetting = false;
            RefreshFeedback();
        }
    }
}


