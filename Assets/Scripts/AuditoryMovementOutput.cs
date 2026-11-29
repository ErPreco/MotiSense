using UnityEngine;

namespace PathFollowTraining
{
    [System.Serializable]
    public class AuditoryMovementOutput : MovementOutput
    {
        protected override bool IsStartDelayed => true;

        [SerializeField]
        private PDToggleMetroData toggleMetroData;
        [SerializeField]
        private PDToggleAudioData toggleAudioData;
        [SerializeField]
        private PDFrequencyData frequencyData;
        [SerializeField]
        private PDAmplitudeData amplitudeData;
        [SerializeField, Range(0, 300)]
        private uint minFrequency = 150;
        [SerializeField, Range(200, 800)]
        private uint maxFrequency = 500;
        [SerializeField, Range(0, 100)]
        private int amp;

        protected override void OnStart()
        {
            maxFrequency = (uint)Mathf.Max(minFrequency, maxFrequency);

            toggleMetroData.Send(true);
        }

        protected override void OnBegin()
        {
            toggleMetroData.Send(false);
            toggleAudioData.Send(true);
        }

        protected override void OnTick(float _, float _value)
        {
            uint frequencyDelta = maxFrequency - minFrequency;
            int frequency = (int)(minFrequency + _value / Movement.WindowHeight * frequencyDelta);
            // frequencyData.Send(frequency);
            amplitudeData.Send(amp);
        }

        protected override void OnFinish()
        {
            toggleAudioData.Send(false);
        }
    }
}
