using System;
using UnityEngine;

namespace Assessment
{
    public class HapticOutput : MonoBehaviour
    {
        [SerializeField]
        private Teensy teensy;
        [SerializeField]
        private Patient patient;
        [SerializeField, Range(0, 0.5f)]
        private float minPower = 0.3f;
        [SerializeField, Range(0.3f, 1)]
        private float maxPower = 0.7f;

        void OnEnable()
        {
            teensy.OnIMUChanged += Teensy_OnIMUChanged;
        }

        private void Teensy_OnIMUChanged(object _sender, Teensy.OnIMUChangedEventArgs _event)
        {
            ERMActuator ERMActuator = new(patient.ProgressPerc, minPower, maxPower);
            teensy.Send(ERMActuator);
        }

        void OnDisable()
        {
            teensy.OnIMUChanged -= Teensy_OnIMUChanged;

            ERMActuator ERMActuator = new(0, 0, 1);
            teensy.Send(ERMActuator);
        }
    }
}
