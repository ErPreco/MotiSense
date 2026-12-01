using UnityEngine;

namespace PathFollowTraining
{
    [System.Serializable]
    public class HapticOutput : PathFollowOutput
    {
        protected override bool IsStartDelayed => true;

        [SerializeField]
        private Teensy teensy;
        [SerializeField, Range(0, 1)]
        private float minPower = 0.2f;
        [SerializeField, Range(0, 1)]
        private float maxPower = 0.8f;

        private bool isBegan;
        private float metroTime;
        private ERMActuator zeroERMActuator;
        private ERMActuator pulseERMActuator;

        protected override void OnStart()
        {
            zeroERMActuator = new(0, 0, 1);
            pulseERMActuator = new(maxPower, 0, 1);
            isBegan = false;
        }

        protected override void OnBegin()
        {
            isBegan = true;
        }

        protected override void OnUpdate()
        {
            if (isBegan) return;

            float pulseDuration = 0.1f;
            if (metroTime <= -pulseDuration)
            {
                teensy.Send(zeroERMActuator);
                metroTime = 1 - pulseDuration;
            }
            else if (metroTime <= 0)
            {
                teensy.Send(pulseERMActuator);
            }

            metroTime -= Time.deltaTime;
        }

        protected override void OnTick(float _, float _value)
        {
            float min = Movement.WindowHeight * minPower;
            float max = Movement.WindowHeight * maxPower;
            _value *= (max - min) / Movement.WindowHeight;
            _value /= max - min;

            ERMActuator ERMActuator = new(_value, minPower, maxPower);
            teensy.Send(ERMActuator);
        }

        protected override void OnStop()
        {
            teensy.Send(zeroERMActuator);
        }

        protected override void OnFinish()
        {
            teensy.Send(zeroERMActuator);
        }
    }
}
