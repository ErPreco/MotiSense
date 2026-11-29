using UnityEngine;

namespace PathFollowTraining
{
    public class PathFollowTrainingController : ActivableController
    {
        [SerializeField]
        private PathFollowTrainingTabUI pathFollowTrainingTabUI;
        [SerializeField]
        private PathFollowMovement pathFollowMovement;

        void OnEnable()
        {
            pathFollowTrainingTabUI.OnPathFollowTrainingStarted += AssessmentUI_OnAssessmentStarted;
        }

        private void AssessmentUI_OnAssessmentStarted(object _sender, PathFollowTrainingTabUI.OnPathFollowTrainingStartedEventArgs _event)
        {
            Show();

            pathFollowMovement.StartMovement(_event.Data);
        }

        void OnDisable()
        {
            pathFollowTrainingTabUI.OnPathFollowTrainingStarted -= AssessmentUI_OnAssessmentStarted;
        }
    }
}
