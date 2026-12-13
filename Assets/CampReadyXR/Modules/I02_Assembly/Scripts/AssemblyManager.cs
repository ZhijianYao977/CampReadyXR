using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

namespace CampReadyXR.Assembly
{
    public sealed class AssemblyManager : MonoBehaviour
    {
        public GameObject stakeStep, poleStep, raiseStep, rainflyStep;
        public GameObject finishedStakes, finishedPoles;
        public GameObject flatFabric, straightPole, raisedTent;
        public XRGrabInteractable bentPole;
        public XRSocketInteractor raiseSocket;
        public GameObject installedRainfly;
        public XRGrabInteractable rainflyBuckle;
        public XRSocketInteractor rainflySocket;
        public XRGrabInteractable stake;
        public XRSocketInteractor stakeSocket, poleSocket;
        public AssemblyMvpController poleAssembly;
        public AssemblyGroundGrab receiverPole;
        public Text title, progress, hint;
        public Button reset;

        static readonly string[] Titles = {
            "Secure the Tent Base", "Assemble the Tent Poles",
            "Raise the Tent", "Attach the Rainfly"
        };
        static readonly string[] Hints = {
            "Grab the stake and release it over the blue corner loop.",
            "Pick up the short poles. Align the pin with the blue socket, then release.",
            "Grab the loose pole end and seat it in the blue corner hole.",
            "Grab the rainfly buckle and clip it into the blue corner socket."
        };

        Vector3 stakePosition;
        Quaternion stakeRotation;
        Vector3 bentPolePosition;
        Quaternion bentPoleRotation;
        Vector3 bucklePosition;
        Quaternion buckleRotation;
        int step;
        float advanceAt = -1f;

        public int CurrentStep => step;
        public XRSocketInteractor CurrentSocket => step == 0 ? stakeSocket : step == 1 ? poleSocket :
            step == 2 ? raiseSocket : rainflySocket;

        void Awake()
        {
            stakePosition = stake.transform.localPosition;
            stakeRotation = stake.transform.localRotation;
            if (bentPole != null)
            {
                bentPolePosition = bentPole.transform.localPosition;
                bentPoleRotation = bentPole.transform.localRotation;
            }
            if (rainflyBuckle != null)
            {
                bucklePosition = rainflyBuckle.transform.localPosition;
                buckleRotation = rainflyBuckle.transform.localRotation;
            }
            reset.onClick.AddListener(ResetFlow);
            SetStep(0);
        }

        void Update()
        {
            if (Keyboard.current != null && Keyboard.current.backspaceKey.wasPressedThisFrame)
            {
                ResetFlow();
                return;
            }

            if (advanceAt >= 0f)
            {
                if (Time.unscaledTime >= advanceAt)
                {
                    if (step == 1) ResetShortPoles();
                    SetStep(step + 1);
                }
                return;
            }

            if (step == 0 && stakeSocket.hasSelection)
            {
                finishedStakes.SetActive(true);
                HideStakeStep();
                ShowSuccess("Tent base secured");
            }
            else if (step == 1 && poleSocket.hasSelection)
            {
                finishedPoles.SetActive(true);
                ShowSuccess("Tent poles assembled");
            }
            else if (step == 2 && raiseSocket != null && raiseSocket.hasSelection)
            {
                HideRaiseStep();
                finishedPoles.SetActive(false);
                flatFabric.SetActive(false);
                raisedTent.SetActive(true);
                ShowSuccess("Inner tent raised");
            }
            else if (step == 3 && rainflySocket != null && rainflySocket.hasSelection)
            {
                HideRainflyStep();
                installedRainfly.SetActive(true);
                ShowSuccess("Tent Assembly Complete", advance: false);
            }
        }

        void HideStakeStep()
        {
            if (stake.isSelected) stake.interactionManager.CancelInteractableSelection(stake);
            stakeStep.SetActive(false);
        }

        void HideRaiseStep()
        {
            if (bentPole != null && bentPole.isSelected)
                bentPole.interactionManager.CancelInteractableSelection(bentPole);
            raiseStep.SetActive(false);
        }

        void HideRainflyStep()
        {
            if (rainflyBuckle != null && rainflyBuckle.isSelected)
                rainflyBuckle.interactionManager.CancelInteractableSelection(rainflyBuckle);
            rainflyStep.SetActive(false);
        }

        void ShowSuccess(string message, bool advance = true)
        {
            hint.text = message;
            hint.color = new Color(.40f, 1f, .52f);
            advanceAt = advance ? Time.unscaledTime + 1.2f : -1f;
        }

        void SetStep(int index)
        {
            step = index;
            advanceAt = -1f;
            stakeStep.SetActive(index == 0);
            poleStep.SetActive(index == 1);
            raiseStep.SetActive(index == 2);
            rainflyStep.SetActive(index == 3);
            if (straightPole != null) straightPole.SetActive(index < 2);
            title.text = Titles[index];
            progress.text = $"STEP {index + 1} / {Titles.Length}";
            hint.text = Hints[index];
            hint.color = Color.white;
        }

        void ResetShortPoles()
        {
            poleAssembly.ResetAssembly();
            if (receiverPole != null) receiverPole.ReturnHome();
        }

        public void ResetFlow()
        {
            if (poleStep.activeSelf) ResetShortPoles();
            HideStakeStep();
            stake.transform.localPosition = stakePosition;
            stake.transform.localRotation = stakeRotation;
            var body = stake.GetComponent<Rigidbody>();
            body.position = stake.transform.position;
            body.rotation = stake.transform.rotation;
            HideRaiseStep();
            if (bentPole != null)
            {
                bentPole.transform.SetLocalPositionAndRotation(bentPolePosition, bentPoleRotation);
                var poleBody = bentPole.GetComponent<Rigidbody>();
                poleBody.position = bentPole.transform.position;
                poleBody.rotation = bentPole.transform.rotation;
                flatFabric.SetActive(true);
                raisedTent.SetActive(false);
            }
            HideRainflyStep();
            if (rainflyBuckle != null)
            {
                rainflyBuckle.transform.SetLocalPositionAndRotation(bucklePosition, buckleRotation);
                var buckleBody = rainflyBuckle.GetComponent<Rigidbody>();
                buckleBody.position = rainflyBuckle.transform.position;
                buckleBody.rotation = rainflyBuckle.transform.rotation;
                installedRainfly.SetActive(false);
            }
            finishedStakes.SetActive(false);
            finishedPoles.SetActive(false);
            SetStep(0);
        }
    }
}





