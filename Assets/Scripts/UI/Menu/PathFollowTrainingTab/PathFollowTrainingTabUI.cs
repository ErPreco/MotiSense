using System;
using UnityEngine;
using UnityEngine.UI;

namespace PathFollowTraining
{
    public class PathFollowTrainingTabUI : ActivablePanelUI
    {
        public event EventHandler<OnPathFollowTrainingStartedEventArgs> OnPathFollowTrainingStarted;
        public class OnPathFollowTrainingStartedEventArgs : EventArgs
        {
            public PathFollowTrainingData Data;
        }

        [SerializeField]
        private UpDownDurationSelectorUI upDownDurationSelectorUI;
        [SerializeField]
        private HoldingDurationSelectorUI holdingDurationSelectorUI;
        [SerializeField]
        private RepsSelectorUI repsSelectorUI;
        [SerializeField]
        private Button startButton;

        void OnEnable()
        {
            startButton.onClick.AddListener(StartAssessment);
        }

        private void StartAssessment()
        {
            Hide();

            OnPathFollowTrainingStarted?.Invoke(this, new OnPathFollowTrainingStartedEventArgs
            {
                Data = new
                    (
                        upDownDurationSelectorUI.Value,
                        holdingDurationSelectorUI.Value,
                        repsSelectorUI.Value,
                        true,
                        false,
                        true
                    )
            });
        }

        void OnDisable()
        {
            startButton.onClick.RemoveListener(StartAssessment);
        }
    }
}
