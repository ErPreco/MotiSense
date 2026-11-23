using UnityEngine;

[System.Serializable]
public class HapticMovementOutput : MovementOutput
{
    protected override float StartDelay => playTime;

    [SerializeField]
    private Teensy teensy;
    [SerializeField, Range(0, 1)]
    private float minPower = 0.2f;
    [SerializeField, Range(0, 1)]
    private float maxPower = 0.8f;

    private float playTime;
    private bool isBegan;
    private float metroTime;
    private ERMActuator zeroERMActuator;
    private ERMActuator pulseERMActuator;

    protected override void OnStart()
    {
        playTime = (OffScreenX - PatientMarkerX) / Movement.Speed;
        zeroERMActuator = new(0, 0, 1);
        pulseERMActuator = new(maxPower, 0, 1);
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

    protected override void OnFinish()
    {
        teensy.Send(zeroERMActuator);
    }
}
