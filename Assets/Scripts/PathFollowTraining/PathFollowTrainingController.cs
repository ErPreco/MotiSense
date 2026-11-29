using UnityEngine;

namespace PathFollowTraining
{
    public class PathFollowTrainingController : ActivableController
    {
        [SerializeField]
        private PathFollowTrainingUI pathFollowTrainingUI;
        [SerializeField]
        private PathFollowMovement pathFollowMovement;

        void OnEnable()
        {
            pathFollowTrainingUI.OnPathFollowTrainingStarted += AssessmentUI_OnAssessmentStarted;
        }

        private void AssessmentUI_OnAssessmentStarted(object _sender, PathFollowTrainingUI.OnPathFollowTrainingStartedEventArgs _event)
        {
            Show();

            pathFollowMovement.StartMovement(_event.Data);
        }

        void OnDisable()
        {
            pathFollowTrainingUI.OnPathFollowTrainingStarted -= AssessmentUI_OnAssessmentStarted;
        }
    }
}
