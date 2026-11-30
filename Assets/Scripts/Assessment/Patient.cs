using System;
using System.Collections.ObjectModel;
using UnityEngine;

namespace Assessment
{
    public class Patient : MonoBehaviour
    {
        public event EventHandler<OnTargetReachedEventArgs> OnTargetReached;
        public class OnTargetReachedEventArgs : EventArgs
        {
            public int TargetIndex;
        }
        public ReadOnlyCollection<int> TargetAngles => Array.AsReadOnly(targetAngles ?? InitializeTargetsArray());
        public int ActiveTargets { get; private set; }

        [SerializeField]
        private Teensy teensy;
        [SerializeField]
        private Transform shankPivot;
        [SerializeField, Range(2, 9)]
        private int targetsCount = 5;

        private int[] targetAngles;
        private int targetReachedCount = 1;     // Skips the first target position since the knee starts relaxed
        private bool isAscending = true;
        private float prevIMUValue;

        // TODO: ONLY FOR TEST
        [Space, SerializeField]
        private bool test;
        [SerializeField, Range(0, 1)]
        private float v;

        void OnEnable()
        {
            teensy.OnIMUChanged += Teensy_OnIMUChanged;
        }

        void Update()
        {
            if (!test) return;

            float angle = v * 90;
            shankPivot.rotation = Quaternion.Euler(0, 0, angle);

            if (isAscending)
            {
                if (angle >= TargetAngles[targetReachedCount])
                {
                    OnTargetReached?.Invoke(this, new OnTargetReachedEventArgs
                    {
                        TargetIndex = targetReachedCount
                    });

                    if (targetReachedCount < ActiveTargets - 1)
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
                if (angle <= TargetAngles[targetReachedCount])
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

        public void Initialize(AssessmentData _data)
        {
            ActiveTargets = _data.TargetsCount;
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
                if (angle >= TargetAngles[targetReachedCount])
                {
                    OnTargetReached?.Invoke(this, new OnTargetReachedEventArgs
                    {
                        TargetIndex = targetReachedCount
                    });

                    if (targetReachedCount < ActiveTargets - 1)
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
                if (angle <= TargetAngles[targetReachedCount])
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

        private int[] InitializeTargetsArray()
        {
            if (targetAngles == null)
            {
                targetAngles = new int[targetsCount];
                for (int i = 0; i < targetsCount; i++)
                {
                    targetAngles[i] = 90 / targetsCount * i;
                }
            }

            return targetAngles;
        }

        // private List<int> InitializeTargetsArray()
        // {
        //     targetAngles.Clear();

        //     // The total amount of targets includes also the 0 and maxAngle angles
        //     int stepAngle = maxAngle / (activeTargets - 1);
        //     for (int i = 0; i < activeTargets; i++)
        //     {
        //         targetAngles.Add(i * stepAngle);
        //     }
        //     return targetAngles;
        // }

        void OnDisable()
        {
            teensy.OnIMUChanged -= Teensy_OnIMUChanged;
        }
    }
}
