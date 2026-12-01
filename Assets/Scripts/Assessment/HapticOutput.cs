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

        protected override void OnStart()
        {
            teensy.OnIMUChanged += Teensy_OnIMUChanged;
        }

        private void Teensy_OnIMUChanged(object _sender, Teensy.OnIMUChangedEventArgs _event)
        {
            ERMActuator ERMActuator = new(Patient.ProgressPerc, minPower, maxPower);
            teensy.Send(ERMActuator);
        }

        protected override void OnStop()
        {
            teensy.OnIMUChanged -= Teensy_OnIMUChanged;

            ERMActuator ERMActuator = new(0, 0, 1);
            teensy.Send(ERMActuator);
        }
    }
}
