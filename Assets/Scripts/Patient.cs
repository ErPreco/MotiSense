using System;
using System.Collections;
using System.Collections.ObjectModel;
using UnityEngine;

public class Patient : MonoBehaviour
{
    public Vector3 MarkerPosition => marker.position;
    public ReadOnlyCollection<float> Errors => Array.AsReadOnly(errorArray);

    [SerializeField]
    private Teensy teensy;
    [SerializeField]
    private Transform marker;
    [SerializeField]
    private VerticalMovementSO movement;
    [SerializeField, Range(0.05f, 0.3f)]
    private float colliderRadius = 0.15f;

    private bool isMoving;
    private bool isTracking;
    private Vector3 nextPosition;
    private float[] errorArray;
    private int errorSampleIdx;
    private float time;

    void OnEnable()
    {
        teensy.OnIMUChanged += Teensy_OnIMUChanged;

        nextPosition = marker.position;
    }

    void Start()
    {
        int errorSamples = Mathf.CeilToInt(movement.TotalDuration / Time.fixedDeltaTime);
        errorArray = new float[errorSamples];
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

        if (isTracking && errorSampleIdx < errorArray.Length)
        {
            float error = marker.position.y - movement.Evaluate(time, true);
            errorArray[errorSampleIdx] = error;

            time += Time.fixedDeltaTime;
            errorSampleIdx++;
        }
    }

    public void StartMovement()
    {
        isMoving = true;
        StartCoroutine(TrackMovementCO());
    }

    public void StopMovement()
    {
        isMoving = false;
        isTracking = false;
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
        yield return new WaitForSeconds(MovementOutput.START_DELAY);

        errorSampleIdx = 0;
        time = 0;
        isTracking = true;

        // float t = 0;

        // while (isMoving)
        // {
        //     float error = marker.position.y - movement.Evaluate(t);

        //     t += Time.deltaTime;

        //     yield return null;
        // }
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
