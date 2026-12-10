using UnityEngine;

namespace Assessment
{
    public class AssessmentController : ActivableController, IActivityController
    {
        [SerializeField]
        private AssessmentTabUI assessmentTabUI;
        [SerializeField]
        private ScenographyUI scenographyUI;
        [SerializeField]
        private MenuButtonUI menuButtonUI;
        [SerializeField]
        private Patient patient;
        [SerializeField]
        private AssessmentMovement assessmentMovement;

        void OnEnable()
        {
            assessmentTabUI.OnAssessmentStarted += AssessmentTabUI_OnAssessmentStarted;
        }

        public void Reset()
        {
            assessmentMovement.StopMovement();

            Hide();
            scenographyUI.Hide();
        }

        private void AssessmentTabUI_OnAssessmentStarted(object _sender, AssessmentTabUI.OnAssessmentStartedEventArgs _event)
        {
            menuButtonUI.SetActiveController(this);

            Show();
            scenographyUI.Show();

            patient.StartMovement(_event.Data);
            assessmentMovement.StartMovement();
        }

        void OnDisable()
        {
            assessmentTabUI.OnAssessmentStarted -= AssessmentTabUI_OnAssessmentStarted;
        }
    }
}
