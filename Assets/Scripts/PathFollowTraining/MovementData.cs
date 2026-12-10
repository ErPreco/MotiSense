using UnityEngine;

public class MovementData
{
    public int AscendDuration { get; private set; }
    public int HoldDuration { get; private set; }
    public int DescendDuration { get; private set; }
    public int RestDuration { get; private set; }
    public int Reps { get; private set; }
    public float Speed { get; private set; }
    public int TotalDuration => (AscendDuration + HoldDuration + DescendDuration + RestDuration) * Reps;
    public float WindowHeight => Camera.main.orthographicSize * 2 * screenHeightAmplitudeRatio;

    private readonly float screenHeightAmplitudeRatio;

    public MovementData(int _ascendDuration, int _holdDuration, int _descendDuration, int _restDuration, int _reps)
    {
        AscendDuration = _ascendDuration;
        HoldDuration = _holdDuration;
        DescendDuration = _descendDuration;
        RestDuration = _restDuration;
        Reps = _reps;
        Speed = 1.5f;                       // Horizontal speed of the wave
        screenHeightAmplitudeRatio = 0.5f;  // Percentage of the screen used to display the squared-off wave of the balloons
    }

    public float Evaluate(float _time, bool _zeroCentered = false, bool _scaled = false)
    {
        // Calculate progress in [0, 1] of a squared-off wave at time _time, where the wave
        // is divided into 4 sections: ascend, hold, descend, rest. 0 is associated to rest,
        // 1 to hold, and the interpolation velocity is determined by the durations of
        // ascending and descending phases (k is the period).
        //
        //       ___         ___        <- 1
        //     /    \      /    \
        //   /       \___/       \___   <- 0
        //  ^           ^           ^
        //  0           k           2k

        int period = AscendDuration + HoldDuration + DescendDuration + RestDuration;
        float t = Mathf.Repeat(_time, period);

        float progress = 0f;
        if (t < AscendDuration)
        {
            progress = t / AscendDuration;
        }
        else if (t < AscendDuration + HoldDuration)
        {
            progress = 1f;
        }
        else if (t < AscendDuration + HoldDuration + DescendDuration)
        {
            progress = 1f - (t - AscendDuration - HoldDuration) / DescendDuration;
        }

        float max = _scaled ? WindowHeight : 1f;
        progress *= max;
        progress -= _zeroCentered ? max * 0.5f : 0;

        return progress;
    }
}
