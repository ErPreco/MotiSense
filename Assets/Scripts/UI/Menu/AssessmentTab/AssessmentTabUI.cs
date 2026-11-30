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
                // Adds 1 to consider the 0 position too.
                Data = new(targetsCountSelectorUI.Value + 1)
            });
        }

        void OnDisable()
        {
            startButton.onClick.RemoveListener(StartAssessment);
        }
    }
}
