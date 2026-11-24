using System;
using UnityEngine;

public class Patient : MonoBehaviour
{
    public Vector3 MarkerPosition => marker.position;

    [SerializeField]
    private Teensy teensy;
    [SerializeField]
    private Transform marker;
    [SerializeField]
    private VerticalMovementSO movement;
    [SerializeField, Range(0.05f, 0.3f)]
    private float colliderRadius = 0.15f;

    private Vector3 nextPosition;

    void OnEnable()
    {
        teensy.OnIMUChanged += Teensy_OnIMUChanged;

        nextPosition = marker.position;
    }

    void Update()
    {
        marker.position = Vector3.Lerp(marker.position, nextPosition, 0.6f);
    }

    void FixedUpdate()
    {
        Collider2D collider = Physics2D.OverlapCircle(marker.position, colliderRadius);
        if (collider != null && collider.TryGetComponent(out Balloon balloon))
        {
            balloon.Pop();
        }
    }

    private void Teensy_OnIMUChanged(object _sender, Teensy.OnIMUChangedEventArgs _event)
    {
        float y = _event.Value * movement.WindowHeight - movement.WindowHeight * 0.5f;
        float hopThreshold = 0.5f;

        // Ignore too large values due to IMU noise
        if (Mathf.Abs(nextPosition.y - y) >= hopThreshold) return;

        nextPosition = new(marker.position.x, y, 0);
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
