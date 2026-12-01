using UnityEngine;

namespace Assessment
{
    public class AssessmentController : ActivableController, IActivityController
    {
        [SerializeField]
        private AssessmentTabUI assessmentTabUI;
        [SerializeField]
        private MenuButtonUI menuButtonUI;
        [SerializeField]
        private Patient patient;
        [SerializeField]
        private AssessmentMovement assessmentMovement;

        void OnEnable()
        {
            assessmentTabUI.OnAssessmentStarted += AssessmentUI_OnAssessmentStarted;
        }

        public void Reset()
        {
            assessmentMovement.StopMovement();

            Hide();
        }

        private void AssessmentUI_OnAssessmentStarted(object _sender, AssessmentTabUI.OnAssessmentStartedEventArgs _event)
        {
            menuButtonUI.SetActiveController(this);

            Show();

            patient.StartMovement(_event.Data);
            assessmentMovement.StartMovement();
        }

        void OnDisable()
        {
            assessmentTabUI.OnAssessmentStarted -= AssessmentUI_OnAssessmentStarted;
        }
    }
}
