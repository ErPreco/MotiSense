using UnityEngine;
using UnityEngine.UI;

public class CalibrationTabUI : ActivablePanelUI
{
    [SerializeField]
    private Teensy teensy;
    [SerializeField]
    private Button bendingCalibrationButton;
    [SerializeField]
    private Button extensionCalibrationButton;

    void OnEnable()
    {
        bendingCalibrationButton.onClick.AddListener(CalibrateBentKnee);
        extensionCalibrationButton.onClick.AddListener(CalibrateExtendedKnee);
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

    void OnDisable()
    {
        bendingCalibrationButton.onClick.AddListener(CalibrateBentKnee);
        extensionCalibrationButton.onClick.AddListener(CalibrateExtendedKnee);
    }
}
