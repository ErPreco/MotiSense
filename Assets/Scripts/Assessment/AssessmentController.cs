using UnityEngine;

namespace Assessment
{
    public class AssessmentController : MonoBehaviour
    {
        [SerializeField]
        private AssessmentUI assessmentUI;
        [SerializeField]
        private GameObject content;
        [SerializeField]
        private Patient patient;
        [SerializeField]
        private VisualOutput visualOutput;

        void OnEnable()
        {
            assessmentUI.OnAssessmentStarted += AssessmentUI_OnAssessmentStarted;
        }

        void Start()
        {
            Hide();
        }

        private void AssessmentUI_OnAssessmentStarted(object _sender, AssessmentUI.OnAssessmentStartedEventArgs _event)
        {
            patient.Initialize(_event.Data);
            visualOutput.Initialize();

            Show();
        }

        private void Show()
        {
            content.SetActive(true);
        }

        private void Hide()
        {
            content.SetActive(false);
        }

        void OnDisable()
        {
            assessmentUI.OnAssessmentStarted -= AssessmentUI_OnAssessmentStarted;
        }
    }
}
