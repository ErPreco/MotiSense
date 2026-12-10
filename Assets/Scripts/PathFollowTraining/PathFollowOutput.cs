using UnityEngine;

namespace PathFollowTraining
{
    [System.Serializable]
    public abstract class PathFollowOutput
    {
        public const int START_DELAY = 8;
        public bool IsFinished { get; private set; }
        protected MovementData Movement { get; private set; }
        protected int TrainingIndex { get; private set; }
        protected float PatientMarkerX { get; private set; }
        protected float MovementOffsetX { get; private set; }
        protected bool HasBegun { get; private set; }
        protected virtual bool IsStartDelayed => false;
        protected virtual bool ZeroCentered => false;
        protected virtual bool Scaled => false;
        /// <summary>True while the output still has something to do after the movement ended.</summary>
        protected virtual bool HasPendingWork => false;

        [SerializeField, Tooltip("Ticks per second, 0 means every frame.")]
        private uint tickRate;

        private int ticksCount;

        public void Start(int _trainingIndex, MovementData _movement, Patient _patient)
        {
            TrainingIndex = _trainingIndex;
            Movement = _movement;
            PatientMarkerX = _patient.MarkerPosition.x;
            MovementOffsetX = PatientMarkerX + Movement.Speed * START_DELAY;
            IsFinished = false;
            HasBegun = false;
            ticksCount = 0;

            OnStart();
        }

        public void Update(float _time)
        {
            float localTime = _time - (IsStartDelayed ? START_DELAY : 0);

            if (!HasBegun && localTime >= 0f)
            {
                HasBegun = true;
                OnBegin();
            }

            OnUpdate();

            if (localTime >= 0f && localTime <= Movement.TotalDuration + 0.1f)
            {
                if (tickRate == 0)
                {
                    OnTick(localTime, Movement.Evaluate(localTime, ZeroCentered, Scaled));
                }
                else
                {
                    float interval = 1f / tickRate;
                    float end = Movement.TotalDuration + 1e-4f;

                    while (ticksCount * interval <= localTime && ticksCount * interval <= end)
                    {
                        // Compute the evaluation on an exact tick, not the given time
                        float t = ticksCount * interval;
                        OnTick(t, Movement.Evaluate(t, ZeroCentered, Scaled));
                        ticksCount++;
                    }
                }
            }

            if (!IsFinished && localTime > Movement.TotalDuration && !HasPendingWork)
            {
                IsFinished = true;
                OnFinish();
            }
        }

        public void Stop()
        {
            OnStop();
        }

        protected virtual void OnStart() { }
        protected virtual void OnBegin() { }
        protected virtual void OnUpdate() { }
        protected virtual void OnTick(float _localTime, float _value) { }
        protected virtual void OnStop() { }
        protected virtual void OnFinish() { }
    }
}
