using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assessment
{
    public class AssessmentTabUI : ActivablePanelUI
    {
        public event EventHandler<OnAssessmentStartedEventArgs> OnAssessmentStarted;
        public class OnAssessmentStartedEventArgs : EventArgs
        {
            public AssessmentData Data;
        }

        [SerializeField]
        private MaxAngleSelectorUI maxAngleSelectorUI;
        [SerializeField]
        private TargetsCountSelectorUI targetsCountSelectorUI;
        [SerializeField]
        private Button startButton;

        void OnEnable()
        {
            startButton.onClick.AddListener(StartAssessment);
        }

        private void StartAssessment()
        {
            Hide();

            OnAssessmentStarted?.Invoke(this, new OnAssessmentStartedEventArgs
            {
                Data = new(maxAngleSelectorUI.Value, targetsCountSelectorUI.Value)
            });
        }

        void OnDisable()
        {
            startButton.onClick.RemoveListener(StartAssessment);
        }
    }
}
