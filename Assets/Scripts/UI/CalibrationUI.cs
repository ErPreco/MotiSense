using UnityEngine;
using UnityEngine.UI;

public class CalibrationUI : MonoBehaviour
{
    [SerializeField]
    private Teensy teensy;
    [SerializeField]
    private KneeMovement kneeMovement;
    [SerializeField]
    private Button bendingCalibrationButton;
    [SerializeField]
    private Button extensionCalibrationButton;
    [SerializeField]
    private Button startButton;

    void OnEnable()
    {
        bendingCalibrationButton.onClick.AddListener(CalibrateBentKnee);
        extensionCalibrationButton.onClick.AddListener(CalibrateExtendedKnee);
        startButton.onClick.AddListener(StartTraining);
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
        kneeMovement.StartMovement();

        gameObject.SetActive(false);
    }

    void OnDisable()
    {
        bendingCalibrationButton.onClick.RemoveListener(CalibrateBentKnee);
        extensionCalibrationButton.onClick.RemoveListener(CalibrateExtendedKnee);
        startButton.onClick.RemoveListener(StartTraining);
    }
}
