using System;
using System.Collections.ObjectModel;
using UnityEngine;

public class DMPatient : MonoBehaviour
{
    public event EventHandler<OnTargetReachedEventArgs> OnTargetReached;
    public class OnTargetReachedEventArgs : EventArgs
    {
        public int TargetIndex;
    }
    public ReadOnlyCollection<int> TargetAngles => Array.AsReadOnly(targetAngles);

    [SerializeField]
    private Teensy teensy;
    [SerializeField]
    private Transform shankPivot;
    [SerializeField]
    private int[] targetAngles;

    private bool isAscending = true;
    private float prevIMUValue;
    private int targetReachedCount = 1;     // Skips the first target position since the knee starts relaxed

    [Range(0, 1)]
    public float v;

    void OnEnable()
    {
        teensy.OnIMUChanged += Teensy_OnIMUChanged;
    }

    void Update()
    {
        float angle = v * 90;
        shankPivot.rotation = Quaternion.Euler(0, 0, angle);

        if (isAscending)
        {
            if (angle >= targetAngles[targetReachedCount])
            {
                OnTargetReached?.Invoke(this, new OnTargetReachedEventArgs
                {
                    TargetIndex = targetReachedCount
                });

                if (targetReachedCount < targetAngles.Length - 1)
                {
                    targetReachedCount++;
                }
                else
                {
                    // Ignores the last target position, it is the first one when descending.
                    targetReachedCount--;
                    isAscending = false;
                }
            }
        }
        else
        {
            if (angle <= targetAngles[targetReachedCount])
            {
                OnTargetReached?.Invoke(this, new OnTargetReachedEventArgs
                {
                    TargetIndex = targetReachedCount
                });

                if (targetReachedCount > 0)
                {
                    targetReachedCount--;
                }
                else
                {
                    // Ignores the first target position when ascending.
                    targetReachedCount++;
                    isAscending = true;
                }
            }
        }
    }

    private void Teensy_OnIMUChanged(object _sender, Teensy.OnIMUChangedEventArgs _event)
    {
        float IMUJerkThreshold = 0.1f;

        // Ignore too large values due to IMU noise
        if (Mathf.Abs(_event.Value - prevIMUValue) >= IMUJerkThreshold) return;
        prevIMUValue = _event.Value;

        float angle = _event.Value * 90;
        shankPivot.rotation = Quaternion.Euler(0, 0, angle);

        if (isAscending)
        {
            if (angle >= targetAngles[targetReachedCount])
            {
                print("GG");

                if (targetReachedCount < targetAngles.Length - 1)
                {
                    targetReachedCount++;
                }
                else
                {
                    // Ignores the last target position, it is the first one when descending.
                    targetReachedCount--;
                    isAscending = false;
                }
            }
        }
        else
        {
            if (angle <= targetAngles[targetReachedCount])
            {
                print("OK");

                if (targetReachedCount > 0)
                {
                    targetReachedCount--;
                }
                else
                {
                    // Ignores the first target position when ascending.
                    targetReachedCount++;
                    isAscending = true;
                }
            }
        }
    }

    void OnDisable()
    {
        teensy.OnIMUChanged -= Teensy_OnIMUChanged;
    }
}
