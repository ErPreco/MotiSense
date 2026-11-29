using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;

namespace PathFollowTraining
{
    public class Patient : MonoBehaviour
    {
        public Vector3 MarkerPosition => marker.position;
        public ReadOnlyCollection<float> Track => Array.AsReadOnly(trackArray);
        public ReadOnlyCollection<float> Errors => Array.AsReadOnly(errorArray);
        public float SignedErrorPerc => errorArray.Average() / movement.WindowHeight * 0.5f;

        [SerializeField]
        private Teensy teensy;
        [SerializeField]
        private Transform marker;
        [SerializeField, Range(0.05f, 0.3f)]
        private float colliderRadius = 0.15f;

        private MovementData movement;
        private bool isMoving;
        private bool isTracking;
        private Vector3 nextPosition;
        private float[] trackArray;
        private float[] errorArray;
        private int trackSampleIdx;
        private float time;

        void OnEnable()
        {
            teensy.OnIMUChanged += Teensy_OnIMUChanged;

            nextPosition = marker.position;
        }

        void Start()
        {
            // int samplesCount = Mathf.FloorToInt(movement.TotalDuration / Time.fixedDeltaTime);
            // trackArray = new float[samplesCount];
            // errorArray = new float[samplesCount];
        }

        void Update()
        {
            if (!isMoving) return;

            marker.position = Vector3.Lerp(marker.position, nextPosition, 0.6f);
        }

        void FixedUpdate()
        {
            Collider2D collider = Physics2D.OverlapCircle(marker.position, colliderRadius);
            if (collider != null && collider.TryGetComponent(out Balloon balloon))
            {
                balloon.Pop();
            }

            if (isTracking && trackSampleIdx < errorArray.Length)
            {
                trackArray[trackSampleIdx] = marker.position.y + movement.WindowHeight * 0.5f;

                float error = marker.position.y - movement.Evaluate(time, true);
                errorArray[trackSampleIdx] = error;

                time += Time.fixedDeltaTime;
                trackSampleIdx++;
            }
        }

        public void StartMovement(MovementData _movement)
        {
            movement = _movement;

            int samplesCount = Mathf.FloorToInt(movement.TotalDuration / Time.fixedDeltaTime);
            trackArray = new float[samplesCount];
            errorArray = new float[samplesCount];

            isMoving = true;
            StartCoroutine(TrackMovementCO());
        }

        public void StopMovement()
        {
            isMoving = false;
        }

        private void Teensy_OnIMUChanged(object _sender, Teensy.OnIMUChangedEventArgs _event)
        {
            float y = _event.Value * movement.WindowHeight - movement.WindowHeight * 0.5f;
            float jerkThreshold = 0.5f;

            // Ignore too large values due to IMU noise
            if (Mathf.Abs(nextPosition.y - y) >= jerkThreshold) return;

            nextPosition = new(marker.position.x, y, 0);
        }

        private IEnumerator TrackMovementCO()
        {
            yield return new WaitForSeconds(PathFollowOutput.START_DELAY);

            trackSampleIdx = 0;
            time = 0;
            isTracking = true;

            yield return new WaitForSeconds(movement.TotalDuration);

            isTracking = false;
        }

        void OnDisable()
        {
            teensy.OnIMUChanged -= Teensy_OnIMUChanged;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(marker.position, colliderRadius);
        }
    }
}
