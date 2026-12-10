using UnityEngine;

namespace PathFollowTraining
{
    public class PathFollowTrainingController : ActivableController, IActivityController
    {
        [SerializeField]
        private PathFollowTrainingSO[] trainingSOArray;
        [SerializeField]
        private PathFollowTrainingTabUI pathFollowTrainingTabUI;
        [SerializeField]
        private ScenographyUI scenographyUI;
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
            pathFollowTrainingTabUI.OnPathFollowTrainingStarted += PathFollowTrainingTabUI_OnPathFollowTrainingStarted;
        }

        void Start()
        {
            pathFollowTrainingTabUI.Initialize(trainingSOArray);
        }

        public void Reset()
        {
            pathFollowMovement.StopMovement();
            scenographyUI.Hide();
            reviewUI.Hide();

            Hide();
        }

        private async void PathFollowTrainingTabUI_OnPathFollowTrainingStarted(object _sender, PathFollowTrainingTabUI.OnPathFollowTrainingStartedEventArgs _event)
        {
            menuButtonUI.SetActiveController(this);

            Show();
            scenographyUI.Show();

            PathFollowTrainingSO trainingSO = trainingSOArray[_event.Data.TrainingIndex];
            MovementData movement = new(trainingSO.AscendDuration, trainingSO.HoldDuration, trainingSO.DescendDuration, trainingSO.RestDuration, trainingSO.Reps);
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
            pathFollowTrainingTabUI.OnPathFollowTrainingStarted -= PathFollowTrainingTabUI_OnPathFollowTrainingStarted;
        }
    }
}
