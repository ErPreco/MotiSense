using UnityEngine;

public class ERMActuator : BaseSerializer
{
    private readonly float value;
    private readonly float minFrequency;
    private readonly float maxFrequency;
    private readonly int actuatorMaxValue;

    public ERMActuator(float _value, float _minFrequency, float _maxFrequency)
    {
        value = _value;
        actuatorMaxValue = (int)Mathf.Pow(2, Teensy.ANALOG_WRITE_RES) - 1;
        minFrequency = actuatorMaxValue * _minFrequency;
        maxFrequency = actuatorMaxValue * _maxFrequency;
    }

    public override string Serialize()
    {
        string code = GetMessageCode("H", "ERM");
        int actuatorValue = Mathf.RoundToInt(minFrequency + value * (maxFrequency - minFrequency));
        return code + actuatorValue;
    }
}
