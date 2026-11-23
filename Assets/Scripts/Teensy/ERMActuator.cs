using UnityEngine;

public class ERMActuator : BaseSerializer
{
    private readonly float value;
    private readonly float minActuatrPower;
    private readonly float maxActuatorPower;
    private readonly int actuatorMaxValue;

    public ERMActuator(float _value, float _minPower, float _maxPower)
    {
        value = _value;
        actuatorMaxValue = (int)Mathf.Pow(2, Teensy.ANALOG_WRITE_RES) - 1;
        minActuatrPower = actuatorMaxValue * _minPower;
        maxActuatorPower = actuatorMaxValue * _maxPower;
    }

    public override string Serialize()
    {
        string code = GetMessageCode("H", "ERM");
        int actuatorValue = Mathf.RoundToInt(minActuatrPower + value * (maxActuatorPower - minActuatrPower));
        return code + actuatorValue;
    }
}
