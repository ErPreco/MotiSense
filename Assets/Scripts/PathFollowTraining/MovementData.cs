using UnityEngine;

public class MovementData
{
    /// <summary>Duration in seconds of the individual up and down movement (not the total duration).</summary>
    public int UpDownDuration { get; private set; }
    /// <summary>Duration in seconds of the individual up and down holding position (not the total duration).</summary>
    public int HoldingDuration { get; private set; }
    public int Reps { get; private set; }
    public float Speed { get; private set; }
    public int TotalDuration => (UpDownDuration + HoldingDuration) * 2 * Reps;
    public float ScreenMultiplier => Camera.main.orthographicSize * 2 * screenHeightAmplitudeRatio / UpDownDuration;
    public float WindowHeight => ScreenMultiplier * UpDownDuration;

    private readonly float screenHeightAmplitudeRatio;

    public MovementData(int _upDownDuration, int _holdingDuration, int _reps)
    {
        UpDownDuration = _upDownDuration;
        HoldingDuration = _holdingDuration;
        Reps = _reps;
        Speed = 1.5f;                       // Horizontal speed of the wave
        screenHeightAmplitudeRatio = 0.5f;  // Percentage of the screen used to display the squared-off wave of the balloons
    }

    public float Evaluate(float _time, bool _zeroCentered = false)
    {
        // Calculate y of a squared-off wave at time, where
        //       ___         ___
        //     /    \      /    \
        //   /       \___/       \___
        //  ^           ^           ^
        //  0           k           2k
        //
        // t1 : upDownDuration
        // t2 : holdingDuration
        // k  : period (2*t1 + 2*t2)
        //
        // Mathf.PingPong travels along k/2, and the plateaus are clamped at -t1/2 and t1/2,
        // then the amplitude is scaled according to the screen height (Camera.orthographicSize)

        float pingPongY = Mathf.PingPong(_time + HoldingDuration * 0.5f, UpDownDuration + HoldingDuration);
        float halfHolding = HoldingDuration * 0.5f;
        float zeroCenterOffset = _zeroCentered ? UpDownDuration * 0.5f : 0;
        float y = ScreenMultiplier * (Mathf.Clamp(pingPongY, halfHolding, halfHolding + UpDownDuration) - halfHolding - zeroCenterOffset);

        return y;
    }
}
