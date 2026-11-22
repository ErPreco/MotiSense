using UnityEngine;

[System.Serializable]
public class HapticMovementOutput : MovementOutput
{
    protected override float StartDelay => playTime;

    [SerializeField]
    private Teensy teensy;
    [SerializeField, Range(0, 1)]
    private float minFrequency = 0.2f;
    [SerializeField, Range(0, 1)]
    private float maxFrequency = 0.8f;

    private float playTime;

    protected override void OnStart()
    {
        playTime = (OffScreenX - PatientMarkerX) / Movement.Speed;
    }

    protected override void OnTick(float _, float _value)
    {
        float min = Movement.WindowHeight * minFrequency;
        float max = Movement.WindowHeight * maxFrequency;
        _value *= (max - min) / Movement.WindowHeight;
        _value /= max - min;

        ERMActuator ERMActuator = new(_value, minFrequency, maxFrequency);
        teensy.Send(ERMActuator);
    }
}
