using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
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
        private TMP_Dropdown trainingDropdown;
        [SerializeField]
        private Button startButton;

        void OnEnable()
        {
            startButton.onClick.AddListener(StartAssessment);
        }

        public void Initialize(IReadOnlyCollection<PathFollowTrainingSO> _trainings)
        {
            trainingDropdown.ClearOptions();
            trainingDropdown.AddOptions(_trainings.Select(t => t.Name).ToList());
        }

        private void StartAssessment()
        {
            Hide();

            OnPathFollowTrainingStarted?.Invoke(this, new OnPathFollowTrainingStartedEventArgs
            {
                Data = new
                    (
                        trainingDropdown.value,
                        true,
                        true,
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
