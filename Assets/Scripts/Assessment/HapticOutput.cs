using System;
using UnityEngine;

namespace Assessment
{
    [System.Serializable]
    public class HapticOutput : AssessmentOutput
    {
        [SerializeField]
        private Teensy teensy;
        [SerializeField, Range(0, 0.5f)]
        private float minPower = 0.3f;
        [SerializeField, Range(0.3f, 1)]
        private float maxPower = 0.7f;

        private float prevPatientProgressPerc;

        protected override void OnStart()
        {
            teensy.OnIMUChanged += Teensy_OnIMUChanged;
            Patient.OnTargetReached += Patient_OnTargetReached;

            prevPatientProgressPerc = 0;
        }

        private void Teensy_OnIMUChanged(object _sender, Teensy.OnIMUChangedEventArgs _event)
        {
            float stepProgress = Patient.ProgressPerc - prevPatientProgressPerc;
            float stepLength = 1f / (Patient.TargetsCount - 1);
            float normStepProgress = stepProgress / stepLength;

            ERMActuator ERMActuator = new(normStepProgress, minPower, maxPower);
            teensy.Send(ERMActuator);
        }

        private void Patient_OnTargetReached(object _sender, Patient.OnTargetReachedEventArgs _event)
        {
            prevPatientProgressPerc = Patient.ProgressPerc;
        }

        protected override void OnStop()
        {
            teensy.OnIMUChanged -= Teensy_OnIMUChanged;
            Patient.OnTargetReached -= Patient_OnTargetReached;

            ERMActuator ERMActuator = new(0, 0, 1);
            teensy.Send(ERMActuator);
        }
    }
}
