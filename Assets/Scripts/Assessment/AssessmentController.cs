using UnityEngine;

namespace Assessment
{
    public class AssessmentController : ActivableController
    {
        [SerializeField]
        private AssessmentUI assessmentUI;
        [SerializeField]
        private Patient patient;
        [SerializeField]
        private VisualOutput visualOutput;

        void OnEnable()
        {
            assessmentUI.OnAssessmentStarted += AssessmentUI_OnAssessmentStarted;
        }

        private void AssessmentUI_OnAssessmentStarted(object _sender, AssessmentUI.OnAssessmentStartedEventArgs _event)
        {
            Show();

            patient.Initialize(_event.Data);
            visualOutput.Initialize();
        }

        void OnDisable()
        {
            assessmentUI.OnAssessmentStarted -= AssessmentUI_OnAssessmentStarted;
        }
    }
}
