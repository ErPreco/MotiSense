using System;
using System.Collections.Generic;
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
        public ReadOnlyCollection<int> TargetAngles => (targetAngles ?? InitializeTargetsArray()).AsReadOnly();

        [SerializeField]
        private Teensy teensy;
        [SerializeField]
        private Transform shankPivot;

        private int maxAngle;
        private int targetsCount;
        private readonly List<int> targetAngles = new();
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
                if (angle >= targetAngles[targetReachedCount])
                {
                    OnTargetReached?.Invoke(this, new OnTargetReachedEventArgs
                    {
                        TargetIndex = targetReachedCount
                    });

                    if (targetReachedCount < targetAngles.Count - 1)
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

        public void Initialize(AssessmentData _data)
        {
            maxAngle = _data.MaxAngle;
            targetsCount = _data.TargetsCount;

            InitializeTargetsArray();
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
                    OnTargetReached?.Invoke(this, new OnTargetReachedEventArgs
                    {
                        TargetIndex = targetReachedCount
                    });

                    if (targetReachedCount < targetAngles.Count - 1)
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

        private List<int> InitializeTargetsArray()
        {
            targetAngles.Clear();

            // The total amount of targets includes also the 0 and maxAngle angles
            int stepAngle = maxAngle / (targetsCount - 1);
            for (int i = 0; i < targetsCount; i++)
            {
                targetAngles.Add(i * stepAngle);
            }
            return targetAngles;
        }

        void OnDisable()
        {
            teensy.OnIMUChanged -= Teensy_OnIMUChanged;
        }
    }
}
