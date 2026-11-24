using UnityEngine;

[System.Serializable]
public abstract class MovementOutput
{
    public bool IsFinished { get; private set; }
    protected VerticalMovementSO Movement { get; private set; }
    protected float PatientMarkerX { get; private set; }
    protected float MovementOffsetX { get; private set; }
    protected virtual float StartDelay => 0;
    protected virtual bool ZeroCentered => false;
    /// <summary>True while the output still has something to do after the movement ended.</summary>
    protected virtual bool HasPendingWork => false;
    protected readonly int StartBips = 8;

    [SerializeField, Tooltip("Ticks per second, 0 means every frame.")]
    private uint tickRate;

    private bool hasBegun;
    private int ticksCount;

    public void Start(VerticalMovementSO _movement, Patient _patient)
    {
        Movement = _movement;
        PatientMarkerX = _patient.MarkerPosition.x;
        MovementOffsetX = PatientMarkerX + Movement.Speed * StartBips;
        IsFinished = false;
        hasBegun = false;
        ticksCount = 0;

        OnStart();
    }

    public void Update(float _time)
    {
        OnUpdate();

        float localTime = _time - StartDelay;

        if (!hasBegun && localTime >= 0f)
        {
            hasBegun = true;
            ticksCount = 0;
            OnBegin();
        }

        if (localTime >= 0f && localTime <= Movement.TotalDuration)
        {
            if (tickRate == 0)
            {
                OnTick(localTime, Movement.Evaluate(localTime, ZeroCentered));
            }
            else
            {
                float interval = 1f / tickRate;
                float end = Movement.TotalDuration + 1e-4f;

                while (ticksCount * interval <= localTime && ticksCount * interval <= end)
                {
                    // Compute the evaluation on an exact tick, not the given time
                    float t = ticksCount * interval;
                    OnTick(t, Movement.Evaluate(t, ZeroCentered));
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

    protected virtual void OnStart() { }
    protected virtual void OnBegin() { }
    protected virtual void OnUpdate() { }
    protected virtual void OnTick(float _localTime, float _value) { }
    protected virtual void OnFinish() { }
}
