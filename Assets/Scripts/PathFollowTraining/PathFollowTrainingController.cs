using UnityEngine;

namespace PathFollowTraining
{
    public class PathFollowTrainingController : ActivableController, IActivityController
    {
        [SerializeField]
        private PathFollowTrainingTabUI pathFollowTrainingTabUI;
        [SerializeField]
        private MenuButtonUI menuButtonUI;
        [SerializeField]
        private Patient patient;
        [SerializeField]
        private PathFollowMovement pathFollowMovement;
        [SerializeField]
        private ReviewUI reviewUI;

        void OnEnable()
        {
            pathFollowTrainingTabUI.OnPathFollowTrainingStarted += AssessmentUI_OnAssessmentStarted;
        }

        public void Reset()
        {
            pathFollowMovement.StopMovement();
            reviewUI.Hide();

            Hide();
        }

        private async void AssessmentUI_OnAssessmentStarted(object _sender, PathFollowTrainingTabUI.OnPathFollowTrainingStartedEventArgs _event)
        {
            menuButtonUI.SetActiveController(this);

            Show();

            MovementData movement = new(_event.Data.UpDownDuration, _event.Data.HoldingDuration, _event.Data.Reps);
            patient.StartMovement(movement);
            bool isMovementFinished = await pathFollowMovement.StartMovement(_event.Data, movement, patient);

            patient.StopMovement();
            if (isMovementFinished)
            {
                reviewUI.StartReview(movement, patient);
            }
        }

        void OnDisable()
        {
            pathFollowTrainingTabUI.OnPathFollowTrainingStarted -= AssessmentUI_OnAssessmentStarted;
        }
    }
}
