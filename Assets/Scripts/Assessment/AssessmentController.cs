using UnityEngine;

namespace Assessment
{
    public class AssessmentController : ActivableController
    {
        [SerializeField]
        private AssessmentTabUI assessmentTabUI;
        [SerializeField]
        private Patient patient;
        [SerializeField]
        private VisualOutput visualOutput;

        void OnEnable()
        {
            assessmentTabUI.OnAssessmentStarted += AssessmentUI_OnAssessmentStarted;
        }

        private void AssessmentUI_OnAssessmentStarted(object _sender, AssessmentTabUI.OnAssessmentStartedEventArgs _event)
        {
            Show();

            patient.Initialize(_event.Data);
            visualOutput.Initialize();
        }

        void OnDisable()
        {
            assessmentTabUI.OnAssessmentStarted -= AssessmentUI_OnAssessmentStarted;
        }
    }
}
