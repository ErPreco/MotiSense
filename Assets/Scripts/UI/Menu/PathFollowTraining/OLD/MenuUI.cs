using UnityEngine;
using UnityEngine.UI;

namespace PathFollowTraining
{
    public class MenuUI : MonoBehaviour
    {
        [SerializeField]
        private Teensy teensy;
        [SerializeField]
        private PathFollowMovement kneeMovement;
        [SerializeField]
        private GameObject panel;
        [SerializeField]
        private Button bendingCalibrationButton;
        [SerializeField]
        private Button extensionCalibrationButton;
        [SerializeField]
        private Toggle visualToggle;
        [SerializeField]
        private Toggle hapticToggle;
        [SerializeField]
        private Toggle audioToggle;
        [SerializeField]
        private Button startButton;

        private bool playVisual;
        private bool playHaptic;
        private bool playAudio;

        void OnEnable()
        {
            bendingCalibrationButton.onClick.AddListener(CalibrateBentKnee);
            extensionCalibrationButton.onClick.AddListener(CalibrateExtendedKnee);
            visualToggle.onValueChanged.AddListener(_v => playVisual = _v);
            hapticToggle.onValueChanged.AddListener(_v => playHaptic = _v);
            audioToggle.onValueChanged.AddListener(_v => playAudio = _v);
            startButton.onClick.AddListener(StartTraining);
        }

        void Start()
        {
            Show();
        }

        public void Open()
        {
            Show();
        }

        private void CalibrateBentKnee()
        {
            IMUBendingCalibration IMUBendingCalibration = new();
            teensy.Send(IMUBendingCalibration);
        }

        private void CalibrateExtendedKnee()
        {
            IMUExtensionCalibration IMUExtensionCalibration = new();
            teensy.Send(IMUExtensionCalibration);
        }

        private void StartTraining()
        {
            // kneeMovement.StartMovement(playVisual, playHaptic, playAudio);
            Hide();
        }

        private void Show()
        {
            panel.SetActive(true);
        }

        private void Hide()
        {
            panel.SetActive(false);
        }

        void OnDisable()
        {
            bendingCalibrationButton.onClick.RemoveListener(CalibrateBentKnee);
            extensionCalibrationButton.onClick.RemoveListener(CalibrateExtendedKnee);
            startButton.onClick.RemoveListener(StartTraining);
        }
    }
}
