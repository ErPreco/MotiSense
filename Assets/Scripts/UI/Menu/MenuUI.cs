using Assessment;
using PathFollowTraining;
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
    private CalibrationTabUI calibrationTabUI;
    [SerializeField]
    private AssessmentTabUI assessmentTabUI;
    [SerializeField]
    private PathFollowTrainingTabUI pathFollowTrainingTabUI;

    void OnEnable()
    {
        calibrationButton.onClick.AddListener(SelectCalibration);
        assessmentButton.onClick.AddListener(SelectAssessment);
        pathFollowTrainingButton.onClick.AddListener(SelectPathFollowTraining);

        assessmentTabUI.OnAssessmentStarted += (_, _) => Hide();
        pathFollowTrainingTabUI.OnPathFollowTrainingStarted += (_, _) => Hide();
    }

    private void SelectCalibration()
    {
        calibrationTabUI.Show();
        assessmentTabUI.Hide();
        pathFollowTrainingTabUI.Hide();
    }

    private void SelectAssessment()
    {
        calibrationTabUI.Hide();
        assessmentTabUI.Show();
        pathFollowTrainingTabUI.Hide();
    }

    private void SelectPathFollowTraining()
    {
        calibrationTabUI.Hide();
        assessmentTabUI.Hide();
        pathFollowTrainingTabUI.Show();
    }

    void OnDisable()
    {
        calibrationButton.onClick.RemoveListener(SelectCalibration);
        assessmentButton.onClick.RemoveListener(SelectAssessment);
        pathFollowTrainingButton.onClick.RemoveListener(SelectPathFollowTraining);
    }
}
