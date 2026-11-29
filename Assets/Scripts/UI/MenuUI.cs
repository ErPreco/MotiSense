using UnityEngine;
using UnityEngine.UI;

public class MenuUI : ActivablePanelUI
{
    protected override bool StartHide => false;

    [SerializeField]
    private Button assessmentButton;
    [SerializeField]
    private Button pathFollowTrainingButton;
    [SerializeField]
    private Button calibrationButton;
    [SerializeField]
    private CalibrationUI calibrationUI;
    [SerializeField]
    private AssessmentUI assessmentUI;
    [SerializeField]
    private PathFollowTrainingUI pathFollowTrainingUI;

    void OnEnable()
    {
        calibrationButton.onClick.AddListener(SelectCalibration);
        assessmentButton.onClick.AddListener(SelectAssessment);
        pathFollowTrainingButton.onClick.AddListener(SelectPathFollowTraining);

        assessmentUI.OnAssessmentStarted += (_, _) => Hide();
        pathFollowTrainingUI.OnPathFollowTrainingStarted += (_, _) => Hide();
    }

    private void SelectCalibration()
    {
        calibrationUI.Show();
        assessmentUI.Hide();
        pathFollowTrainingUI.Hide();
    }

    private void SelectAssessment()
    {
        calibrationUI.Hide();
        assessmentUI.Show();
        pathFollowTrainingUI.Hide();
    }

    private void SelectPathFollowTraining()
    {
        calibrationUI.Hide();
        assessmentUI.Hide();
        pathFollowTrainingUI.Show();
    }

    void OnDisable()
    {
        calibrationButton.onClick.RemoveListener(SelectCalibration);
        assessmentButton.onClick.RemoveListener(SelectAssessment);
        pathFollowTrainingButton.onClick.RemoveListener(SelectPathFollowTraining);
    }
}
