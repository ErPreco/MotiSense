using UnityEngine;

public class ERMActuator : BaseSerializer
{
    private readonly float value;
    private readonly float minActuatorPower;
    private readonly float maxActuatorPower;
    private readonly int actuatorMaxValue;

    public ERMActuator(float _value, float _minPower, float _maxPower)
    {
        value = Mathf.Clamp01(_value);
        actuatorMaxValue = (int)Mathf.Pow(2, Teensy.ANALOG_WRITE_RES) - 1;
        minActuatorPower = actuatorMaxValue * Mathf.Clamp01(_minPower);
        maxActuatorPower = actuatorMaxValue * Mathf.Clamp01(_maxPower);
    }

    public override string Serialize()
    {
        string code = GetMessageCode("H", "ERM");
        int actuatorValue = Mathf.RoundToInt(minActuatorPower + value * (maxActuatorPower - minActuatorPower));
        return code + actuatorValue;
    }
}
